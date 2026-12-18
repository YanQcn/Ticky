using System;
using System.Linq;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

class StepItem {public string name="";public bool done;}
class Transfer {
 public int version=1;
 public List<Item> tasks;
 public Dictionary<string,string> colors=new Dictionary<string,string>();
}
partial class Ticky {
 string search="";
 int period;
 bool toolsOpen;
 string[] dates={"全部","今日","明日","本周","逾期"};
 static string[] cycles={"不重复","每天","每周","每月"};
 string[] palette={"65BFA9","6BA6ED","C591E7","E8A354","E47888","9DAA58"};
 DateTime lastMinute=DateTime.Now;
 static DateTime Moment(string value){return DateTime.ParseExact(value,"yyyy-MM-dd HH:mm",System.Globalization.CultureInfo.InvariantCulture);}
 static string Countdown(Item i,DateTime now,out string color){
 var span=Moment(i.deadline)-now;
 color=span.TotalMinutes<=-1?"F87366":span.TotalHours<=1?"FF905B":span.TotalHours<=24?"E6B340":"";
 int mins=(int)Math.Ceiling(span.TotalMinutes);
 if(mins==0)return "即将截止";
 int n=Math.Abs(mins);
 return (mins<0?"逾期 ":"剩 ")+(n>=1440?n/1440+"天"+n%1440/60+"时":n>=60?n/60+"时"+n%60+"分":n+"分");
 }
 bool Matches(Item i){
 if(filter!=""&&i.project!=filter)return false;
 if(search!=""&&(i.title+" "+i.project+" "+String.Join(" ",i.steps.Select(z=>z.name))).IndexOf(search,StringComparison.OrdinalIgnoreCase)<0)return false;
 if(period==0)return true;
 if(period==4)return Late(i);
 var stamp=i.deadline!=""?i.deadline:i.due;
 if(stamp=="")return false;
 DateTime day=Moment(stamp).Date,today=DateTime.Today;
 DateTime monday=today.AddDays(-(((int)today.DayOfWeek+6)%7));
 return period==3?day>=monday&&day<monday.AddDays(7):day==today.AddDays(period-1);
 }
 IEnumerable<Item> VisibleItems(){
 var items=d.tasks.Where(i=>(i.done!="")==history&&Matches(i));
 if(history)return items.OrderByDescending(i=>i.done);
 if(!d.autoSort)return items;
 return items.OrderByDescending(i=>i.high).ThenBy(i=>i.deadline==""?"9999-99":i.deadline);
 }
 void Toolbar(DockPanel root){
 var bar=new StackPanel();
 var row=new DockPanel();
 var q=new TextBox{Text=search,Background=panel,Foreground=fg,CaretBrush=accent,Padding=new Thickness(5),BorderThickness=new Thickness(0),VerticalContentAlignment=VerticalAlignment.Center,ToolTip="搜索任务、项目或子任务，回车查询"};
 Action run=()=>{search=q.Text.Trim();Draw();};
 q.KeyDown+=(s,e)=>{if(e.Key==Key.Enter)run();};
 Put(row,Btn("清空",()=>{period=0;search=filter="";Draw();},"重置筛选",12,muted),Dock.Right);
 Put(row,Btn("搜索",run,"",12,accent),Dock.Right);
 Put(row,q);bar.Children.Add(row);
 var tabs=new System.Windows.Controls.Primitives.UniformGrid{Rows=1};
 for(int j=0;j<dates.Length;j++){int k=j;tabs.Children.Add(Btn(dates[j],()=>{period=k;search=q.Text.Trim();if(k==4)history=false;Draw();},"按截止时间，无截止时按提醒时间",12,k==period?accent:muted));}
 bar.Children.Add(tabs);Put(root,bar,Dock.Top);
 }
 string ProjectColor(string name){
 string value;if(d.colors.TryGetValue(name,out value))return value;
 return palette[name.Aggregate(0,(x,c)=>(x*31+c)%palette.Length)];
 }
 void Trash(){
 StackPanel p;var w=Dialog("回收站",out p);
 if(d.trash.Count==0)p.Children.Add(new TextBlock{Text="暂无已删除待办"});
 foreach(var t in d.trash){
 var row=new DockPanel{Margin=new Thickness(0,6,0,6)};
 var restore=new Button{Content="恢复",Padding=new Thickness(6,3,6,3)};
 restore.Click+=delegate{w.Close();Restore(t);};
 Put(row,restore,Dock.Right);Put(row,Text(t.title,14,Brushes.Black));p.Children.Add(row);
 }
 if(d.trash.Count>0)ButtonOf(p,"清空回收站",()=>{if(Yes("永久清空回收站里的所有任务？")){d.trash.Clear();w.Close();Change();}});
 w.ShowDialog();
 }
 void Restore(Item t){if(!d.trash.Remove(t))return;d.tasks.Insert(0,t);history=t.done!="";filter=search="";period=0;Change();}
 DateTime undoUntil;
 void RemoveItem(Item i){undoUntil=DateTime.Now.AddSeconds(20);d.tasks.Remove(i);d.trash.Insert(0,i);Change();}
 static void Advance(Item i,Item next){
 var from=Moment(i.due);var to=from;
 int anchor=i.monthDay>0?i.monthDay:from.Day;
 do{
 if(i.repeat==3){
 var month=to.AddMonths(1);
 to=new DateTime(month.Year,month.Month,Math.Min(anchor,DateTime.DaysInMonth(month.Year,month.Month)),from.Hour,from.Minute,0);
 }else to=to.AddDays(i.repeat==2?7:1);
 }while(to.Date<=DateTime.Today);
 next.monthDay=anchor;next.repeat=i.repeat;next.due=Stamp(to);
 if(i.deadline!="")next.deadline=Stamp(Moment(i.deadline)+(to-from));
 next.steps=i.steps.Select(z=>new StepItem{name=z.name}).ToList();
 }
 void EditExtras(StackPanel p,Item i,TextBox project,out Action apply){
 var colors=new ComboBox{Margin=new Thickness(0,4,0,6)};
 colors.Items.Add("沿用项目颜色");
 foreach(string c in palette)colors.Items.Add(new TextBlock{Text="●  "+new[]{"薄荷","海蓝","丁香","琥珀","珊瑚","青橄榄"}[Array.IndexOf(palette,c)],Foreground=ColorOf(c)});
 colors.SelectedIndex=0;p.Children.Add(colors);
 var steps=Field(p,"子任务 · 每行一项，勾选已完成项可用 [x] 前缀",String.Join(Environment.NewLine,i.steps.Select(z=>(z.done?"[x] ":"")+z.name)));
 steps.AcceptsReturn=true;steps.Height=85;steps.VerticalScrollBarVisibility=ScrollBarVisibility.Auto;
 apply=delegate{
 if(project.Text.Trim()!=""&&colors.SelectedIndex>0)d.colors[project.Text.Trim()]=palette[colors.SelectedIndex-1];
 i.steps=steps.Text.Split('\n').Select(x=>x.Trim()).Select(x=>new StepItem{done=x.StartsWith("[x]"),name=x.StartsWith("[x]")?x.Substring(3).Trim():x}).Where(z=>z.name!="").ToList();
 };
 }
 void Steps(Item i){
 StackPanel p;var w=Dialog("子任务",out p);
 var boxes=new List<CheckBox>();
 foreach(var z in i.steps){var box=new CheckBox{Content=new TextBlock{Text=z.name,TextWrapping=TextWrapping.Wrap},IsChecked=z.done,Margin=new Thickness(2,6,2,6)};boxes.Add(box);p.Children.Add(box);}
 ButtonOf(p,"保存进度",()=>{for(int j=0;j<boxes.Count;j++)i.steps[j].done=boxes[j].IsChecked==true;w.Close();Change();});
 w.ShowDialog();
 }
 static bool Shortcut(string value,out uint mods,out uint code){
 mods=0x4000;code=0;
 var parts=value.ToUpperInvariant().Replace(" ","").Split('+');
 foreach(var m in parts.Take(parts.Length-1)){if(m=="ALT")mods|=1;else if(m=="CTRL")mods|=2;else if(m=="SHIFT")mods|=4;else return false;}
 if((mods&3)==0||!Regex.IsMatch(parts.Last(),"^[A-Z0-9]$"))return false;
 code=parts.Last()[0];return true;
 }
 bool Bind(string value){
 uint mods,code;if(!Shortcut(value,out mods,out code))return false;
 if(hot&&value.Equals(d.shortcut,StringComparison.OrdinalIgnoreCase))return true;
 if(hot)UnregisterHotKey(hwnd,1);
 if(RegisterHotKey(hwnd,1,mods,code)){d.shortcut=value;hot=true;return true;}
 hot=Shortcut(d.shortcut,out mods,out code)&&RegisterHotKey(hwnd,1,mods,code);return false;
 }
 string ExportText(){return js.Serialize(new Transfer{tasks=d.tasks,colors=d.colors});}
 Transfer Inspect(string raw){
 var data=js.Deserialize<Transfer>(raw);
 if(data==null||data.version!=1||data.tasks==null||data.colors==null)throw new Exception("无法识别任务文件");
 foreach(var t in data.tasks){
 Guid id;
 if(t==null||!Guid.TryParse(t.id,out id)||String.IsNullOrWhiteSpace(t.title)||t.project==null||t.steps==null||t.steps.Any(z=>z==null||String.IsNullOrWhiteSpace(z.name))||t.repeat<0||t.repeat>3||t.monthDay<0||t.monthDay>31||t.daily&&String.IsNullOrEmpty(t.due))throw new Exception("任务格式错误");
 foreach(var v in new[]{t.due,t.done,t.deadline})if(v!="")Moment(v);
 }
 if(data.colors.Values.Any(c=>!Regex.IsMatch(c,"^[0-9A-Fa-f]{6}$")))throw new Exception("颜色格式错误");
 var known=new HashSet<string>(d.tasks.Concat(d.trash).Select(t=>t.id));
 data.tasks=data.tasks.Where(t=>known.Add(t.id)).ToList();return data;
 }
 void TransferFile(bool import){
 Microsoft.Win32.FileDialog fd=import?(Microsoft.Win32.FileDialog)new Microsoft.Win32.OpenFileDialog():new Microsoft.Win32.SaveFileDialog{FileName="Ticky-"+DateTime.Today.ToString("yyyyMMdd")+".json"};
 fd.Filter="Ticky JSON|*.json";if(fd.ShowDialog(this)!=true)return;
 try{
 if(!import){
 if(Path.GetFullPath(fd.FileName).StartsWith(dir+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new Exception("请选择数据目录以外的位置");
 File.WriteAllText(fd.FileName,ExportText(),Encoding.UTF8);Notify("已导出 "+d.tasks.Count+" 条任务");return;
 }
 var data=Inspect(File.ReadAllText(fd.FileName));
 if(data.tasks.Count==0){MessageBox.Show("没有可新增的任务");return;}
 if(!Yes("合并 "+data.tasks.Count+" 条新任务？相同 ID 已跳过。"))return;
 foreach(var pair in data.colors)if(!d.colors.ContainsKey(pair.Key))d.colors[pair.Key]=pair.Value;
 d.tasks.AddRange(data.tasks);Change();
 }catch(Exception e){MessageBox.Show(e.Message,"导入或导出失败");}
 }

 void FeatureTest(){
 d.mode=0;history=false;
 var now=DateTime.Today;string color;
 var t=new Item{title="Alpha",deadline=Stamp(now.AddHours(12)),project="P"};
 t.steps.Add(new StepItem{name="Beta",done=true});d.tasks.Add(t);
 if(!Countdown(t,now,out color).Contains("12时")||color!="E6B340")throw new Exception("countdown");
 Countdown(t,now.AddHours(13),out color);if(color!="F87366")throw new Exception("overdue");
 period=1;search="beta";if(!Matches(t))throw new Exception("search");
 period=2;if(Matches(t))throw new Exception("tomorrow");
 t.deadline=Stamp(now.AddDays(1));if(!Matches(t))throw new Exception("tomorrow positive");t.deadline=Stamp(now);period=3;if(!Matches(t))throw new Exception("week");
 period=4;t.deadline=Stamp(now.AddDays(-1));if(!Matches(t))throw new Exception("overdue filter");period=0;search="";d.autoSort=true;
 if(!VisibleItems().First().high||VisibleItems().First(x=>!x.high)!=t)throw new Exception("sort");
 d.colors["P"]="65BFA9";if(ProjectColor("P")!="65BFA9")throw new Exception("color");
 var exported=ExportText();if(exported.Contains("\"key\"")||Inspect(exported).tasks.Count!=0)throw new Exception("duplicate");
 RemoveItem(t);if(Read(file).trash.Count!=1)throw new Exception("trash");
 Restore(t);if(Read(file).tasks[0].steps.Count!=1)throw new Exception("restore");
 d.tasks.Remove(t);if(Inspect(exported).tasks.Single().title!="Alpha")throw new Exception("import");
 var a=new Item{daily=true,repeat=3,due="2099-01-31 10:00"};var b=new Item();var c=new Item();
 Advance(a,b);Advance(b,c);if(c.due!="2099-03-31 10:00"||b.due!="2099-02-28 10:00")throw new Exception("month");
 a.repeat=2;Advance(a,b);if(b.due!="2099-02-07 10:00")throw new Exception("week");
 uint mods,code;if(!Shortcut("Ctrl+Shift+T",out mods,out code)||mods!=0x4006||code!=84||Shortcut("A",out mods,out code))throw new Exception("shortcut");
 d.taskFont=18;toolsOpen=true;Draw();Save();if(Read(file).taskFont!=18)throw new Exception("font");
 }
}
