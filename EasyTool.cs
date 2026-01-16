using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace EasyTool
{
    public partial class EasyTool : Form
    {
        public EasyTool()
        {
            InitializeComponent();
        }

        private void button15_Click(object sender, EventArgs e)
        {
            string format = formatTextBox.Text;
            if (string.IsNullOrWhiteSpace(format)) return;
            string[] strings = format.Split('\n');
            int len = strings.Length;
            StringBuilder sbu = new StringBuilder();
            for (int i = 0; i < len; i++)
            {
                sbu.Append($"{Underline2Upper(strings[i],false)}\n");
            }
            sql.Text = sbu.ToString();
        }

        private static string Underline2Upper(string format,bool bigFirst)
        {
            StringBuilder builder = new StringBuilder();
            char[] charArray = format.ToLower().ToCharArray();
            if (charArray.Length<=0)
            {
                return "";
            }
            bool nextIsUpper = false;
            if (bigFirst)
            {
                builder.Append(charArray[0].ToString().ToUpper());
            }
            else
            {
                if (charArray[0]=='_')
                {
                    nextIsUpper = true;
                }
                else
                {
                    builder.Append(charArray[0]);
                }
            }
            for (int i = 1; i < charArray.Length; i++)
            {
                char c = charArray[i];
                if (c.Equals('_'))
                {
                    nextIsUpper = true;
                    continue;
                }

                if (nextIsUpper)
                {
                    string info = c.ToString();
                    builder.Append(info.ToUpper());
                    nextIsUpper = false;
                    continue;
                }
                builder.Append(c);
            }

            return builder.ToString();
        }

        private void button20_Click(object sender, EventArgs e)
        {
            string format = formatTextBox.Text;
            if (string.IsNullOrWhiteSpace(format)) return;
            string[] strings = format.Split('\n');
            int len = strings.Length;
            StringBuilder sbu = new StringBuilder();
            for (int i = 0; i < len; i++)
            {
                sbu.Append($"{hump2Underline(strings[i])}\r\n");
            }
            sql.Text = sbu.ToString();

        }

        public string hump2UnderlineInnoreFirst(string str)
        {
            StringBuilder builder = new StringBuilder();
            char[] charArray = str.ToCharArray();
            for (int i = 0; i < charArray.Length; i++)
            {
                char c = charArray[i];
                if (c > 64 && c < 91)
                {
                    if (i != 0)
                    {
                        builder.Append("_");
                    }
                    builder.Append((char)(c + 32));
                }
                else
                {
                    builder.Append(c);
                }
            }
            return builder.ToString();
        }


        public string hump2Underline(string str)
        {
            StringBuilder builder = new StringBuilder();
            char[] charArray = str.ToCharArray();
            foreach (char c in charArray)
            {
                if (c > 64 && c < 91)
                {
                    builder.Append("_");
                    builder.Append((char)(c + 32));
                }
                else
                {
                    builder.Append(c);
                }
            }

            return builder.ToString();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            string format = formatTextBox.Text;
            if (string.IsNullOrWhiteSpace(format)) return;

            bool isInitial = true;
            StringBuilder builder = new StringBuilder();
            //[0]字段名称
            char[] charArray = format.ToCharArray();
            foreach (char c in charArray)
                if (c == '_')
                {
                    builder.Append(' ');
                    isInitial = true;
                }
                else
                {
                    if (isInitial)
                    {
                        builder.Append(c.ToString().ToUpper());
                        isInitial = false;
                    }
                    else
                    {
                        builder.Append(c);
                    }
                }

            sql.Text = builder.ToString().ToLower();
        }

        private void button19_Click(object sender, EventArgs e)
        {
            string format = formatTextBox.Text;
            if (string.IsNullOrWhiteSpace(format)) return;
            sql.Text = format.ToLower();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            string format = formatTextBox.Text;
            if (string.IsNullOrWhiteSpace(format)) return;

            StringBuilder builder = new StringBuilder();
            //[0]字段名称
            char[] charArray = format.ToCharArray();
            foreach (char c in charArray)
                if (c == ' ')
                    builder.Append('_');
                else
                    builder.Append(c);
            sql.Text = builder.ToString().ToUpper();
        }

        private void button16_Click(object sender, EventArgs e)
        {
            string format = formatTextBox.Text;
            if (string.IsNullOrWhiteSpace(format)) return;

            sql.Text = format.ToUpper();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            string content = formatTextBox.Text;
            StringBuilder sbdOutput = new StringBuilder();
            if (content != null)
            {
                StringBuilder sbdInput = new StringBuilder(content);
                for (int intIndex = 0; intIndex < sbdInput.Length; intIndex++)
                {
                    char chrInput = sbdInput[intIndex];
                    if (chrInput == '"')
                        sbdOutput.Append("\\" + chrInput);
                    else if (chrInput != '\n' && chrInput != '\r' && chrInput != '\t') sbdOutput.Append(chrInput);
                }
            }
            sql.Text = sbdOutput.ToString();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            string content = formatTextBox.Text;
            sql.Text = Base64.EncodeBase64(content);
        }

        private void button14_Click(object sender, EventArgs e)
        {
            string content = formatTextBox.Text;
            sql.Text = Base64.DecodeBase64(content);
        }

        private void divide_Click(object sender, EventArgs e)
        {
            string format = formatTextBox.Text;
            if (string.IsNullOrWhiteSpace(format)) return;
            string[] strings = format.Split('\n');
            int len = strings.Length;
            string di = divider.Text.Trim();
            StringBuilder sbu = new StringBuilder();
            for (int i = 0; i < len; i++)
            {
                sbu.Append($"{strings[i].Replace("\r", "")}{di}");
            }
            sql.Text = sbu.ToString();
        }

        private void button18_Click(object sender, EventArgs e)
        {
            string format = formatTextBox.Text;
            if (string.IsNullOrWhiteSpace(format)) return;
            string[] strings = format.Split('\n');
            int len = strings.Length;
            StringBuilder sbu = new StringBuilder();
            int num;
            if (!int.TryParse(numStart.Text, out num))
            {
                num = 1;
            }
            for (int i = 0; i < len; i++)
            {
                sbu.Append($"{num}) {strings[i]}\n");
                num++;
            }

            sql.Text = sbu.ToString();
        }

        private void button17_Click(object sender, EventArgs e)
        {
            StringBuilder result = new StringBuilder(100);
            string prefix = this.prefix.Text;
            string divider = this.divider.Text;
            if (int.TryParse(numStart.Text, out int num1) && int.TryParse(numEnd.Text, out int num2))
            {
                for (int i = num1; i <= num2; i++)
                {
                    result.Append(prefix + i)
                        .Append(divider);
                }

                sql.Text = result.ToString();
            }
            else
            {
                MessageBox.Show(@"起终必须为数字");
            }
        }

        private void button21_Click(object sender, EventArgs e)
        {
            string format = formatTextBox.Text;
            if (string.IsNullOrWhiteSpace(format)) return;
            string[] strings = format.Split('\n');
            int len = strings.Length;
            string prefixText = normalPrefix.Text;
            StringBuilder sbu = new StringBuilder();
            for (int i = 0; i < len; i++)
            {
                sbu.Append($"{prefixText}{strings[i]}\n");
            }

            sql.Text = sbu.ToString();
        }

        private void button22_Click(object sender, EventArgs e)
        {
            string format = formatTextBox.Text;
            if (string.IsNullOrWhiteSpace(format)) return;
            string[] strings = format.Split('\n');
            int len = strings.Length;
            string sufixText = normalSuffix.Text;
            StringBuilder sbu = new StringBuilder();
            for (int i = 0; i < len; i++)
            {
                sbu.Append($"{strings[i].Replace("\r", "")}{sufixText}\r\n");
            }

            sql.Text = sbu.ToString();
        }

        private void replace_Click(object sender, EventArgs e)
        {
            string oldStr = oldTextbox.Text;
            string newStr = NewTextbox.Text;
            string text = formatTextBox.Text;
            sql.Text=text.Replace(oldStr, newStr);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string format = formatTextBox.Text;
            string dvd = divider.Text;
            if (string.IsNullOrWhiteSpace(format)) return;
            sql.Text=format.Replace(dvd, "\r\n");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string dir = formatTextBox.Text;


        }

        private void button3_Click(object sender, EventArgs e)
        {
            string startDirectoryPath = from_directory_textBox.Text;
            List<FileInfo> lst = new List<FileInfo>();
            string strPath = startDirectoryPath;
            string searchText = check_textBox.Text;
            List<FileInfo> lstFiles = getFile(strPath, "."+ suffix_textBox.Text, lst);
            foreach (FileInfo shpFile in lstFiles)
            {
                if (check(shpFile.FullName,searchText))
                {
                    formatTextBox.Text += shpFile.FullName + "\r\n";
                }
            }

            MessageBox.Show(@"查找完成");
        }

        /// <summary>
        /// 去除文件bom头后的字符
        /// </summary>
        /// <param name="buffer"></param>
        /// <returns></returns>
        public static string GetUTF8String(byte[] buffer,out bool result)
        {
            result = false;
            if (buffer == null)
                return null;

            if (buffer.Length <= 3)
            {
                return Encoding.UTF8.GetString(buffer);
            }

            byte[] bomBuffer = new byte[] { 0xef, 0xbb, 0xbf };

            if (buffer[0] == bomBuffer[0]
                && buffer[1] == bomBuffer[1]
                && buffer[2] == bomBuffer[2])
            {
                result = true;
                return new UTF8Encoding(false).GetString(buffer, 3, buffer.Length - 3);
            }

            return Encoding.UTF8.GetString(buffer);
        }

        public bool clean(string path)
        {
            byte[] bs = File.ReadAllBytes(path);
            byte[] bomBuffer = new byte[] { 0xef, 0xbb, 0xbf };
            if (bs.Length<=3)
            {
                return false;
            }
            if (bs[0] == bomBuffer[0]
                && bs[1] == bomBuffer[1]
                && bs[2] == bomBuffer[2])
            {
                using (var sink = new StreamWriter(path, false, new System.Text.UTF8Encoding(false)))
                {
                    sink.Write(new UTF8Encoding(false).GetString(bs, 3, bs.Length - 3));
                }
            }
            return false;
        }

        public bool check(string path,string searchText)
        {
            StreamReader sr = new StreamReader(path, Encoding.UTF8);
            string line;
            while ((line = sr.ReadLine()) != null)
            {
                if(line.IndexOf(searchText, StringComparison.Ordinal)>-1)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 获得目录下所有文件或指定文件类型文件(包含所有子文件夹)
        /// </summary>
        /// <param name="path">文件夹路径</param>
        /// <param name="extName">扩展名可以多个 例如 .mp3.wma.rm</param>
        public List<FileInfo> getFile(string path, string extName, List<FileInfo> lst)
        {
            try
            {
                string[] dir = Directory.GetDirectories(path); //文件夹列表   
                DirectoryInfo fdir = new DirectoryInfo(path);
                FileInfo[] file = fdir.GetFiles();
                if (file.Length != 0 || dir.Length != 0) //当前目录文件或文件夹不为空                   
                {
                    foreach (FileInfo f in file) //显示当前目录所有文件   
                    {
                        if (extName.ToLower().IndexOf(f.Extension.ToLower(), StringComparison.Ordinal) >= 0)
                        {
                            lst.Add(f);
                        }
                    }
                    foreach (string d in dir)
                    {
                        getFile(d, extName, lst);//递归   
                    }
                }
                return lst;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return lst;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string text = formatTextBox.Text;
            text = text.Replace("\"", "\'");
            string[] strings = text.Split('\n');
            int len = strings.Length;
            StringBuilder sbu = new StringBuilder();
            sbu.AppendLine("StringBuilder sbu = new StringBuilder();");
            for (int i = 0; i < len; i++)
            {
                sbu.AppendLine($"sbu.Append(\"{strings[i].Replace("\r","").Replace("\n","")}\");");
            }
            sql.Text = sbu.ToString();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string format = formatTextBox.Text;
            if (string.IsNullOrWhiteSpace(format)) return;
            string[] strings = format.Split('\n');
            int len = strings.Length;
            StringBuilder sbu = new StringBuilder();
            for (int i = 0; i < len; i++)
            {
                if (string.IsNullOrWhiteSpace(strings[i]))
                {
                    continue;
                }
                sbu.Append($"{strings[i]}\n");
            }

            sql.Text = sbu.ToString();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (int.TryParse(numStart.Text, out int numS) && int.TryParse(this.divider.Text, out int numDivid))
            {
                numS -= 1;
                string format = formatTextBox.Text;
                if (string.IsNullOrWhiteSpace(format)) return;
                string[] strings = format.Split('\n');
                int len = strings.Length;
                StringBuilder sbu = new StringBuilder();
                numDivid++;
                for (int i = numS; i < len; i+= numDivid)
                {
                    sbu.Append($"{strings[i]}\n");
                }
                sql.Text = sbu.ToString();
            }
            else
            {
                MessageBox.Show(@"起终必须为数字");
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            string format = formatTextBox.Text;
            if (string.IsNullOrWhiteSpace(format)) return;
            string strPatten = regex_textBox.Text;
            Regex rex = new Regex(strPatten, RegexOptions.IgnoreCase);
            MatchCollection matches = rex.Matches(format);
            StringBuilder sbu = new StringBuilder();
            // 提取匹配项
            foreach (Match match in matches)
            {
                sbu.AppendLine(match.Value);
            }
            sql.Text = sbu.ToString();

        }

        private void button11_Click(object sender, EventArgs e)
        {
            string content = formatTextBox.Text;
            sql.Text = UrlTool.UrlDecode(content);
        }

        private void button10_Click(object sender, EventArgs e)
        {
            string content = formatTextBox.Text;
            sql.Text = UrlTool.UrlEncode(content);
        }

        private void cleanBom_Click(object sender, EventArgs e)
        {
            string startDirectoryPath = from_directory_textBox.Text;
            List<FileInfo> lst = new List<FileInfo>();
            string strPath = startDirectoryPath;
            List<FileInfo> lstFiles = getFile(strPath, "." + suffix_textBox.Text, lst);
            foreach (FileInfo shpFile in lstFiles)
            {
                if (clean(shpFile.FullName))
                {
                    formatTextBox.Text += shpFile.FullName + "\r\n";
                }
            }

            MessageBox.Show(@"查找完成");
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            string format = formatTextBox.Text;
            if (string.IsNullOrWhiteSpace(format)) return;
            string[] strings = format.Split('\n');
            for (int i = 0, len = strings.Length; i < len; i++)
            {
                strings[i] = strings[i].Replace("\t", "    ");
            }

            int maxLength = getMaxLength(strings);
            string sufixText = normalSuffix.Text;
            StringBuilder sbu = new StringBuilder();
            for (int i = 0, len = strings.Length; i < len; i++)
            {
                sbu.Append($"{strings[i].Replace("\r", "")}{new string(' ', maxLength-strings[i].Length)}{sufixText}\r\n");
            }

            sql.Text = sbu.ToString();
        }

        private int getMaxLength(string[] strings)
        {
            int max = 0;
            foreach (string s in strings)
            {
                max = s.Length > max ? s.Length : max;
            }
            return max;
        }

        private void button12_Click_1(object sender, EventArgs e)
        {
            formatTextBox.Text = sql.Text;
            sql.Text = "";
        }

        private void button23_Click(object sender, EventArgs e)
        {
            Clipboard.SetDataObject(sql.Text.Trim());
        }

        private void button24_Click(object sender, EventArgs e)
        {
            IDataObject iData = Clipboard.GetDataObject();
            if (iData != null && iData.GetDataPresent(DataFormats.Text))
            {
                //如果剪贴板中的数据是文本格式 
                this.formatTextBox.Text = (string)iData.GetData(DataFormats.Text);//检索与指定格式相关联的数据 
            }
            else
            {
                MessageBox.Show("目前剪贴板中数据不可转换为文本", "错误");
            }
        }

        private void vo_extract_Click(object sender, EventArgs e)
        {
            
        }

        private void button24_Click_1(object sender, EventArgs e)
        {
            string xml = formatTextBox.Text;
            sql.Text = FormatXml(xml);
        }

        private string FormatXml(string sUnformattedXml)
        {
            XmlDocument xd = new XmlDocument(); 
            xd.LoadXml(sUnformattedXml); 
            StringBuilder sb = new StringBuilder(); 
            StringWriter sw = new StringWriter(sb); 
            XmlTextWriter xtw = null;
            try
            {
                using (xtw = new XmlTextWriter(sw))
                {
                    xtw.Formatting = System.Xml.Formatting.Indented;
                    xtw.Indentation = 1;
                    xtw.IndentChar = ' ';
                    xd.WriteTo(xtw);
                }
            }
            finally
            {
                xtw?.Close();
            } 
            return sb.ToString();
        }
        private void button27_Click(object sender, EventArgs e)
        {
            string format = formatTextBox.Text;
            if (string.IsNullOrWhiteSpace(format)) return;

            StringBuilder builder = new StringBuilder();
            //[0]字段名称
            char[] charArray = format.ToCharArray();
            foreach (char c in charArray)
                if (c == ' ')
                    builder.Append('_');
                else
                    builder.Append(c);
            sql.Text = builder.ToString().ToLower();
        }

        private void button28_Click(object sender, EventArgs e)
        {
            string format = formatTextBox.Text;
            if (string.IsNullOrWhiteSpace(format)) return;
            string[] strings = format.Split('\n');
            int len = strings.Length;
            StringBuilder sbu = new StringBuilder();
            for (int i = 0; i < len; i++)
            {
                sbu.Append($"{hump2UnderlineInnoreFirst(strings[i])}\n");
            }
            sql.Text = sbu.ToString();
        }

        private void bu_format_josn_Click(object sender, EventArgs e)
        {
            string format = formatTextBox.Text;
            if (string.IsNullOrWhiteSpace(format)) return;
            sql.Text = ConvertJsonString(format);
        }
        private string ConvertJsonString(string str)
        {
            //格式化json字符串
            JsonSerializer serializer = new JsonSerializer();
            TextReader tr = new StringReader(str);
            JsonTextReader jtr = new JsonTextReader(tr);
            object obj = serializer.Deserialize(jtr);
            if (obj != null)
            {
                StringWriter textWriter = new StringWriter();
                JsonTextWriter jsonWriter = new JsonTextWriter(textWriter)
                {
                    Formatting = Newtonsoft.Json.Formatting.Indented,
                    Indentation = 4,
                    IndentChar = ' '
                };
                serializer.Serialize(jsonWriter, obj);
                return textWriter.ToString();
            }
            else
            {
                return str;
            }
        }

        private void encodeChange_Click(object sender, EventArgs e)
        {
            string format = formatTextBox.Text;
            if (string.IsNullOrWhiteSpace(format)) return;
            //4种编码  
            Encoding utf8 = Encoding.UTF8;
            Encoding utf16 = Encoding.Unicode;
            Encoding gb = Encoding.GetEncoding("gbk");
            //Encoding b5 = Encoding.GetEncoding("big5");

            //转换得到4种编码的字节流  
            //byte[] bbytes = Encoding.Convert(utf16, b5, u16bytes);
            byte[] u16bytes = utf16.GetBytes(format);
            byte[] u8bytes = Encoding.Convert(utf16, utf8, u16bytes);
            byte[] gbytes = Encoding.Convert(utf16, gb, u16bytes);

            sql.Text = utf8.GetString(gbytes);
        }

        private void button29_Click(object sender, EventArgs e)
        {
            string s1 = formatTextBox.Text;
            string s2 = sql.Text;
            string[] s1List = s1.Replace("\r","").Split('\n');
            string[] s2List = s2.Replace("\r", "").Split('\n');
            int len = s1List.Length > s2List.Length ? s2List.Length : s1List.Length;
            StringBuilder sbu = new StringBuilder();
            for (int i = 0; i < len; i++)
            {
                sbu.AppendLine(s1List[i] + s2List[i]);
            }
            sql.Text = sbu.ToString();
        }


        private void button31_Click(object sender, EventArgs e)
        {
            string format = formatTextBox.Text;
            if (string.IsNullOrWhiteSpace(format)) return;
            string[] strings = format.Split('\n');
            int len = strings.Length;
            StringBuilder sbu = new StringBuilder();
            for (int i = 0; i < len; i++)
            {
                sbu.AppendLine($"{strings[i].Replace("\r", "").Trim()}");
            }
            sql.Text = sbu.ToString();
        }


        private void button32_Click_1(object sender, EventArgs e)
        {
            string data = data_textBox.Text;
            string splitChar = split_char_txt.Text;
            string[] lines = data.Split('\n');
            StringBuilder sbu = new StringBuilder();
            int lineNo = int.Parse(textBox_init.Text);
            foreach (var buf in lines)
            {
                string re=buf.Replace("\r", "");
                string[] split = re.Split(new[]{ splitChar }, StringSplitOptions.RemoveEmptyEntries);
                string formatText = format_textBox.Text;
                
                //处理正索引
                for (int i = 0; i < split.Length; i++)
                {
                    formatText = formatText.Replace($"{{{i}}}", split[i]);
                }

                int negtiveLength = -split.Length;
                int positiveLength = split.Length;
                //处理负索引
                for (; negtiveLength < 0; negtiveLength++)
                {
                    formatText = formatText.Replace($"{{{negtiveLength}}}", split[negtiveLength+positiveLength]);
                }

                formatText = formatText.Replace($"{{i}}", lineNo + "");
                lineNo++;
                sbu.AppendLine(formatText);
            }

            result_textBox.Text = sbu.ToString();
        }

        private void button34_Click(object sender, EventArgs e)
        {
            string text=formatTextBox.Text;
            string[] strings = text.Split('\n');
            string targetStr = check_textBox.Text;
            string newStr = NewTextbox.Text;
            HashSet<string> strSet = new HashSet<string>();
            foreach (var item in strings)
            {
                int index=item.IndexOf(targetStr);
                string part=item.Substring(0, index);
                strSet.Add(part);
            }
            StringBuilder sbu = new StringBuilder();
            foreach (var item in strSet)
            {
                sbu.AppendLine($"{item}{newStr}");
            }
            sql.Text = sbu.ToString();
        }

        private void button36_Click(object sender, EventArgs e)
        {
            string format = formatTextBox.Text;
            if (string.IsNullOrWhiteSpace(format)) return;
            string[] strings = format.Split('\n');
            int len = strings.Length;
            StringBuilder sbu = new StringBuilder();
            for (int i = 0; i < len; i++)
            {
                sbu.Append($"{Underline2Upper(strings[i],true)}\n");
            }
            sql.Text = sbu.ToString();
        }

        private void button37_Click(object sender, EventArgs e)
        {
            string format = formatTextBox.Text;
            if (string.IsNullOrWhiteSpace(format)) return;
            string[] strings = format.Split('\n');
            int len = strings.Length;
            StringBuilder sbu = new StringBuilder();
            for (int i = 0; i < len; i++)
            {
                if (strings[i].Trim().StartsWith("--"))
                {
                    continue;
                }
                sbu.AppendLine($"{strings[i].Substring(0,strings[i].IndexOf("--")>0?strings[i].IndexOf("--"):strings[i].Length)}");
            }
            sql.Text = sbu.ToString();
        }

        private void button25_Click(object sender, EventArgs e)
        {
            string filePath = split_char_txt.Text;
            string[] attrNames = data_textBox.Text.Split('\n');
            string content = File.ReadAllText(filePath);
            Dictionary<string,string> pcDic= GetPropertyAndItsComment(content);
            StringBuilder sbu = new StringBuilder();
            foreach (var attrName in attrNames)
            {
                string buf=attrName.Trim();
                sbu.AppendLine($"{hump2UnderlineInnoreFirst(buf)} {(pcDic.ContainsKey(buf) ? pcDic[buf] : buf)}");
            }
            result_textBox.Text=sbu.ToString();
        }

        /// <summary>
        /// 获取所有属性和对应的文档注释
        /// </summary>
        /// <param name="codeContent"></param>
        /// <returns></returns>
        private Dictionary<string, string> GetPropertyAndItsComment(string codeContent)
        {
            Dictionary<string, string> result= new Dictionary<string, string>();
            SyntaxTree tree = CSharpSyntaxTree.ParseText(codeContent);
            CompilationUnitSyntax root = tree.GetCompilationUnitRoot();
            var classDec = (NamespaceDeclarationSyntax)root.Members[0];
            var programDeclaration = (ClassDeclarationSyntax)classDec.Members[0];
            foreach (MemberDeclarationSyntax mem in programDeclaration.Members)
            {
                if (mem is PropertyDeclarationSyntax)
                {
                    PropertyDeclarationSyntax pro = (PropertyDeclarationSyntax)mem;
                    result.Add(pro.Identifier.Text, GetDocComment(mem));
                }
            }
            return result;
        }

        /// <summary>
        /// 获取注释内容并做处理
        /// </summary>
        /// <param name="pro"></param>
        /// <returns></returns>
        private string GetDocComment(MemberDeclarationSyntax pro)
        {
            foreach (SyntaxTrivia trivia in pro.GetLeadingTrivia())
            {
                if (trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia)
                    || trivia.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia)
                    )
                {
                    string conmment = trivia.ToString().Replace("///","");
                    conmment = conmment.Replace("<summary>", "");
                    conmment = conmment.Replace("</summary>", "");
                    conmment = conmment.Trim();
                    return conmment;
                }
            }
            return "";
        }

        private void button26_Click(object sender, EventArgs e)
        {
            string filePath = split_char_txt.Text;
            string[] attrNames = data_textBox.Text.Split('\n');
            string content = File.ReadAllText(filePath);
            Dictionary<string, string> pcDic = GetPropertyAndItsComment(content);
            StringBuilder sbu = new StringBuilder();
            foreach (var attrName in attrNames)
            {
                string buf = attrName.Trim();
                sbu.AppendLine($"{buf} {(pcDic.ContainsKey(buf) ? pcDic[buf] : buf)}");
            }
            result_textBox.Text = sbu.ToString();
        }

        private void button38_Click(object sender, EventArgs e)
        {
            string format = formatTextBox.Text;
            string dvd = divider.Text;
            if (string.IsNullOrWhiteSpace(dvd))
            {
                MessageBox.Show("请指定分隔符");
                return;
            }
            string[] strings = format.Split(new string[] { dvd },StringSplitOptions.None);
            sql.Text = string.Join(dvd, strings.Distinct().ToList());

        }

        private void cleanDumpLine_Click(object sender, EventArgs e)
        {
            string format = formatTextBox.Text;
            if (string.IsNullOrWhiteSpace(format)) return;
            string[] strings = format.Split('\n');
            int len = strings.Length;
            List<string> lines = new List<string>();
            for (int i = 0; i < len; i++)
            {
                if (!string.IsNullOrWhiteSpace(strings[i]))
                {
                    lines.Add(strings[i].ToLower());
                }
            }
            sql.Text = string.Join("\n",lines.Distinct());
        }


        private void button4_Click_1(object sender, EventArgs e)
        {
            string left=  filePath.Text;
            string right= from_directory_textBox.Text;
            if (!string.IsNullOrWhiteSpace(left) 
                && !string.IsNullOrWhiteSpace(right)) {
                List<string> list = FindCommonFiles(left, right);
                sql.Text = string.Join("\r\n",list);
            }
        }

        public List<string> FindCommonFiles(string path1, string path2)
        {
            // 参数校验
            if (string.IsNullOrEmpty(path1)) throw new ArgumentException("路径不能为空", nameof(path1));
            if (string.IsNullOrEmpty(path2)) throw new ArgumentException("路径不能为空", nameof(path2));
            if (!Directory.Exists(path1)) throw new DirectoryNotFoundException($"目录不存在: {path1}");
            if (!Directory.Exists(path2)) throw new DirectoryNotFoundException($"目录不存在: {path2}");

            // 获取两个目录下的所有文件（不包含子目录）
            var filesInPath1 = Directory.GetFiles(path1);
            var filesInPath2 = Directory.GetFiles(path2);

            // 提取纯文件名（不包含路径）
            var fileNamesInPath1 = filesInPath1.Select(f => Path.GetFileName(f));
            var fileNamesInPath2 = filesInPath2.Select(f => Path.GetFileName(f));

            // 找出两个集合中都存在的文件名（使用不区分大小写的比较器）
            var commonFileNames = fileNamesInPath1.Intersect(fileNamesInPath2, StringComparer.OrdinalIgnoreCase);

            // 返回结果列表
            return commonFileNames.ToList();
        }

        private void button30_Click(object sender, EventArgs e)
        {
            sql.Text = DateTime.Now.ToString("yyyyMMddHHmm00");
        }

        private void button35_Click(object sender, EventArgs e)
        {
            string format = formatTextBox.Text;
            if (string.IsNullOrWhiteSpace(format)) return;
            string[] lines = format.Split('\n');
            string text = sql.Text;
            foreach (var line in lines)
            {
                string[] kv = line.Split(':');
                text = text.Replace(kv[0],kv[1]);
            }
            sql.Text = text;
        }

        private void button39_Click(object sender, EventArgs e)
        {
            string format = formatTextBox.Text;
            if (string.IsNullOrWhiteSpace(format)) return;
            List<string> textList = GetTextLinesIgnoreEmpty(format);
            sql.Text = string.Join("\r\n", textList.OrderBy(p => p));
        }

        private static List<string> GetTextLinesIgnoreEmpty(string format)
        {
            string[] lines = format.Split('\n', '\r');
            List<string> textList = new List<string>();
            foreach (var line in lines)
            {
                string v = line.Trim();
                if (string.IsNullOrWhiteSpace(v)) continue;
                textList.Add(v);
            }

            return textList;
        }

        private void button40_Click(object sender, EventArgs e)
        {
            string format = formatTextBox.Text;
            if (string.IsNullOrWhiteSpace(format)) return;
            List<string> textList = GetTextLinesIgnoreEmpty(format);
            sql.Text = string.Join("\r\n", textList.OrderByDescending(p => p));
        }
    }
}
