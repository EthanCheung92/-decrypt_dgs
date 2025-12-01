using SharpCompress.Archives;
using System; // 基础命名空间
using System.Collections.Generic; // 泛型集合
using System.ComponentModel; // 组件模型
using System.Data; // 数据处理
using System.Drawing; // 图形处理
using System.IO; // 文件操作
using System.Linq; // LINQ查询
using System.Runtime.InteropServices; // 用于DllImport
using System.Runtime.InteropServices.ComTypes;
using System.Text; // 字符串处理
using System.Text.RegularExpressions;
using System.Threading.Tasks; // 异步任务
using System.Windows.Forms; // WinForms界面

namespace notepad__ // 命名空间定义
{
    public partial class Form1 : Form // Form1窗体类
    {
        public Form1() // 构造函数
        {
            InitializeComponent(); // 初始化窗体控件
        }

        private byte[] pBuffer = new byte[0x100000]; // 1MB缓冲区
        private int bufferSize = 0x100000; // 缓冲区大小



        // 文件转存方法
        public bool Encode(FileInfo sFile, FileInfo dFile)
        {
            // 直接用目标文件名，不做替换
            string temp = dFile.FullName;
            FileStream sf = sFile.OpenRead();
            FileStream tf = new FileStream(temp, FileMode.Create, FileAccess.Write);

            int count = 0;
            bool finish = false;
            while (true)
            {
                count = sf.Read(pBuffer, 0, bufferSize);
                if (count > 0)
                {
                    tf.Write(pBuffer, 0, count);
                }
                else
                {
                    finish = true;
                    break;
                }
            }

            sf.Close();
            tf.Close();

            if (!finish)
            {
                File.Delete(temp);
                return false;
            }

            // 不再需要WinExec移动文件，直接写到目标文件即可
            return true;

        }


        public static string SanitizePath(string fullPath)
        {
            if (string.IsNullOrEmpty(fullPath))
                return fullPath;

            string directory = Path.GetDirectoryName(fullPath);
            string fileName = Path.GetFileName(fullPath);
            byte[] tttt = Encoding.UTF8.GetBytes(fileName);

            string cleanedFileName = SanitizeFileName(fileName);

            return Path.Combine(directory ?? "", cleanedFileName);
        }

        private static string SanitizeFileName(string fileName)
        {

            // 1. 扩展控制字符范围（包含ISO-8859-1控制字符）
            fileName = Regex.Replace(fileName, @"[\x00-\x1F\x7F\u0080-\u009F]", "");

            // 2. 全类型空格处理（包含不间断空格、零宽空格等）
            fileName = Regex.Replace(fileName, @"[\u00A0\u1680\u180E\u2000-\u200F\u2028-\u202F\u205F\u3000\uFEFF]", "");

            // 3. 增强符号过滤（表情符号+数学符号+货币符号等）
            fileName = Regex.Replace(fileName, @"[\u20A0-\u20CF\u2100-\u214F\u2190-\u21FF\u2300-\u23FF\u2500-\u257F\u25A0-\u25FF\u2600-\u27BF\u2900-\u297F\u2B00-\u2BFF\uD83C-\uDBFF\uDC00-\uDFFF]", "");

            // 4. 移除Windows文件名非法字符（保留路径分隔符）
            string invalidChars = new string(Path.GetInvalidFileNameChars());
            fileName = Regex.Replace(fileName, $"[{Regex.Escape(invalidChars)}]", "");

            return fileName;
        }

        [DllImport("kernel32.dll")] // 导入WinExec API
        public static extern int WinExec(string exeName, int operType); // WinExec声明

        // 主处理按钮点击事件
        private void button1_Click(object sender, EventArgs e)
        {
            string sourceDir = textBox_file_lujing.Text; // 源文件夹路径
            string destDir = textBox_file_lujingnew.Text; // 目标文件夹路径

            if (!Directory.Exists(sourceDir))
            {
                MessageBox.Show("源文件夹不存在！");
                return;
            }

            if (!Directory.Exists(destDir))
            {
                Directory.CreateDirectory(destDir);
            }


            //jieya
            //using (var archive = ArchiveFactory.Open("file.rar"))
            //{
            //    archive.WriteToDirectory("output");
            //}
            richTextBox1.Clear(); // 清空输出框

            // 遍历源目录，查找所有.rar和.zip文件，并显示到richTextBox2
            richTextBox2.Clear();

            string[] unicode1 = Directory.GetFiles(sourceDir, "*", SearchOption.AllDirectories);
            foreach (string archiveFile in unicode1)
            {
                string cleanedFileName = SanitizePath(archiveFile);

                File.Move(archiveFile, cleanedFileName); // 修改文件名

            }


            string[] archiveFiles = Directory.GetFiles(sourceDir, "*.*", SearchOption.AllDirectories)
            .Where(f => f.EndsWith(".rar", StringComparison.OrdinalIgnoreCase) || f.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
            .ToArray();
            foreach (string archiveFile in archiveFiles)
            {
                richTextBox2.AppendText(archiveFile + Environment.NewLine);
            }

            // 第一步：将所有文件名追加.c，并将原扩展名的.改成_
            var cFiles = new List<string>(); // 保存追加.c后的文件路径
            string[] files = Directory.GetFiles(sourceDir, "*", SearchOption.AllDirectories); // 获取源文件夹及所有子文件夹的所有文件
            foreach (string filePath in files) // 遍历每个文件
            {
                FileInfo fi = new FileInfo(filePath);
                string fileName = fi.Name; // 原文件名
                int lastDotIndex = fileName.LastIndexOf('.');
                // 将最后一个.替换为_，再追加.c
                string fileNameWithUnderscore = (lastDotIndex > 0)
                    ? fileName.Substring(0, lastDotIndex) + "_" + fileName.Substring(lastDotIndex + 1)
                    : fileName;
                string newFileName = fileNameWithUnderscore + ".c"; // 新文件名
                string newFilePath = Path.Combine(fi.DirectoryName, newFileName); // 保持原目录结构
                try
                {
                    File.Move(filePath, newFilePath); // 修改文件名
                    cFiles.Add(newFilePath); // 记录新文件路径
                }
                catch (Exception ex)
                {
                    richTextBox1.AppendText($"追加.c失败: {filePath} -> {newFilePath}，原因: {ex.Message}{Environment.NewLine}");
                }
            }

            // 保留源目录下所有空目录结构到目标目录
            string[] allDirs = Directory.GetDirectories(sourceDir, "*", SearchOption.AllDirectories);
            foreach (string srcSubDir in allDirs)
            {
                // 判断是否为空目录（无文件且无子目录）
                bool isEmpty = Directory.GetFiles(srcSubDir).Length == 0 && Directory.GetDirectories(srcSubDir).Length == 0;
                if (isEmpty)
                {
                    // 计算相对路径
                    string relativePath = srcSubDir.Substring(sourceDir.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                    string destSubDir = Path.Combine(destDir, relativePath);
                    if (!Directory.Exists(destSubDir))
                    {
                        Directory.CreateDirectory(destSubDir);
                    }
                }
            }

            // 第二步：遍历追加.c的文件，执行encode并保存到目标路径下追加.zhf，且原扩展名的.改成_
            var zhfFiles = new List<string>(); // 保存追加.zhf后的文件路径
            string[] files1 = Directory.GetFiles(sourceDir, "*", SearchOption.AllDirectories); // 获取源文件夹及所有子文件夹的所有文件

            progressBar1.Minimum = 0;
            progressBar1.Maximum = files1.Length;
            progressBar1.Value = 0;

            for (int i = 0; i < files1.Length; i++)
            {
                string filePath = files1[i];
                FileInfo sFile = new FileInfo(filePath);
                string fileName = sFile.Name;
                int lastDotIndex = fileName.LastIndexOf('.');
                string fileNameWithUnderscore = (lastDotIndex > 0)
                    ? fileName.Substring(0, lastDotIndex) + "_" + fileName.Substring(lastDotIndex + 1)
                    : fileName;
                string destFileName = fileNameWithUnderscore + ".zhf";

                // 保持原目录结构
                string relativePath = Path.GetDirectoryName(filePath.Substring(sourceDir.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
                string destSubDir = string.IsNullOrEmpty(relativePath) ? destDir : Path.Combine(destDir, relativePath);
                if (!Directory.Exists(destSubDir))
                {
                    Directory.CreateDirectory(destSubDir);
                }
                string destFilePath = Path.Combine(destSubDir, destFileName);

                FileInfo dFile = new FileInfo(destFilePath);
                bool result = Encode(sFile, dFile);
                if (result)
                {
                    zhfFiles.Add(destFilePath);
                }
                else
                {
                    richTextBox1.AppendText($"encode失败: {filePath} -> {destFilePath}{Environment.NewLine}");
                    try
                    {
                        if (File.Exists(destFilePath))
                            File.Delete(destFilePath);
                    }
                    catch (Exception ex)
                    {
                        richTextBox1.AppendText($"删除失败: {destFilePath}，原因: {ex.Message}{Environment.NewLine}");
                    }
                }

                // 更新进度条和文本
                progressBar1.Value = i + 1;
                label_progress.Text = $"共 {files1.Length} 个文件，当前第 {i + 1} 个，进度 {progressBar1.Value * 100 / files1.Length}%";
                Application.DoEvents(); // 刷新界面
            }
            // 第三步：删除源路径下追加.c的文件，并将倒数第一个下划线改回.
            foreach (string cFilePath in cFiles)
            {
                try
                {
                    if (File.Exists(cFilePath))
                    {
                        // 去掉最后两个字符
                        string dir = Path.GetDirectoryName(cFilePath);
                        string fileName = Path.GetFileName(cFilePath);
                        string newFileName = fileName.Substring(0, fileName.Length - 2);

                        // 查找倒数第一个下划线并替换为点
                        int lastUnderscore = newFileName.LastIndexOf('_');
                        if (lastUnderscore != -1)
                        {
                            newFileName = newFileName.Substring(0, lastUnderscore) + "." + newFileName.Substring(lastUnderscore + 1);
                        }

                        string newFilePath = Path.Combine(dir, newFileName);

                        // 重命名文件
                        File.Move(cFilePath, newFilePath);
                    }
                }
                catch (Exception ex)
                {
                    richTextBox1.AppendText($"重命名失败: {cFilePath}，原因: {ex.Message}{Environment.NewLine}");
                }
            }

            // 第四步：删除目标路径下追加.c.zhf的文件，并将倒数第一个下划线改回.
            foreach (string zhfFilePath in zhfFiles)
            {
                try
                {
                    if (File.Exists(zhfFilePath))
                    {
                        // 去掉最后六个字符
                        string dir = Path.GetDirectoryName(zhfFilePath);
                        string fileName = Path.GetFileName(zhfFilePath);
                        string newFileName = fileName.Substring(0, fileName.Length - 6);

                        // 查找倒数第一个下划线并替换为点
                        int lastUnderscore = newFileName.LastIndexOf('_');
                        if (lastUnderscore != -1)
                        {
                            newFileName = newFileName.Substring(0, lastUnderscore) + "." + newFileName.Substring(lastUnderscore + 1);
                        }

                        string newFilePath = Path.Combine(dir, newFileName);

                        // 使用WinExec进行重命名（移动）
                        string cmdline = $"cmd /c move /y \"{zhfFilePath}\" \"{newFilePath}\"";
                        WinExec(cmdline, 0);
                    }
                }
                catch (Exception ex)
                {
                    richTextBox1.AppendText($"重命名失败: {zhfFilePath}，原因: {ex.Message}{Environment.NewLine}");
                }
            }

            MessageBox.Show("处理完成！");
        }

        // 浏览源文件夹按钮事件
        private void button_liulan_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog()) // 创建文件夹浏览对话框
            {
                dialog.Description = "请选择一个文件夹"; // 设置对话框描述
                dialog.ShowNewFolderButton = true; // 允许新建文件夹
                if (dialog.ShowDialog() == DialogResult.OK) // 用户选择了文件夹
                {
                    string selectedPath = dialog.SelectedPath; // 获取选择的路径
                    textBox_file_lujing.Text = selectedPath; // 设置源路径文本框
                    textBox_file_lujingnew.Text = selectedPath + "_zhf"; // 设置目标路径文本框
                }
            }
        }


        // 浏览目标文件夹按钮事件
        private void button_liulannew_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog()) // 创建文件夹浏览对话框
            {
                dialog.Description = "请选择一个文件夹"; // 设置对话框描述
                dialog.ShowNewFolderButton = true; // 允许新建文件夹
                if (dialog.ShowDialog() == DialogResult.OK) // 用户选择了文件夹
                {
                    string selectedPath = dialog.SelectedPath; // 获取选择的路径
                    textBox_file_lujingnew.Text = selectedPath; // 设置目标路径文本框
                }
            }
        }
    }
}