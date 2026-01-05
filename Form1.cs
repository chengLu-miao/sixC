namespace SixC_6
{
    public partial class Form1 : Form
    {
        // 1. 分类存储各相机的图片路径
        private Dictionary<string, List<string>> _cameraImagePaths = new Dictionary<string, List<string>>()
        {
            { "相机1", new List<string>() },
            { "相机2", new List<string>() },
            { "相机3", new List<string>() },
            { "相机4", new List<string>() },
            { "相机5", new List<string>() },
            { "相机6", new List<string>() }
        };

        // 2. 相机与PictureBox的映射关系（核心：一一对应）
        private Dictionary<string, PictureBox> _cameraPictureBoxMap;

        //日志初始化
        public static string logFilePath = "log.txt";  // 日志文件路径
        private static int limit_days = 3;
        private static readonly object locklog = new object();  //日志锁
        public Form1()
        {
            InitializeComponent();
            InitComboBox();
            InitCameraPictureBoxMap();
            panel2.Resize += PanelImages_Resize;
            button1.Click += button1_Click;
        }
        private void LayoutImages()
        {
            // 获取Panel的客户区大小（排除边框）
            int panelWidth = panel2.ClientSize.Width;
            int panelHeight = panel2.ClientSize.Height;

            // 计算每个单元格的尺寸：3列、2行
            int cellWidth = panelWidth / 3;   // 列宽 = Panel宽度 ÷ 3
            int cellHeight = panelHeight / 2; // 行高 = Panel高度 ÷ 2

            // 逐个设置PictureBox的位置和大小
            // 第1行（3列）
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Size = new Size(cellWidth, cellHeight);

            pictureBox2.Location = new Point(cellWidth, 0);
            pictureBox2.Size = new Size(cellWidth, cellHeight);

            pictureBox3.Location = new Point(cellWidth * 2, 0);
            pictureBox3.Size = new Size(panelWidth - cellWidth * 2, cellHeight); // 解决整除误差

            // 第2行（3列）
            pictureBox4.Location = new Point(0, cellHeight);
            pictureBox4.Size = new Size(cellWidth, cellHeight);

            pictureBox5.Location = new Point(cellWidth, cellHeight);
            pictureBox5.Size = new Size(cellWidth, cellHeight);

            pictureBox6.Location = new Point(cellWidth * 2, cellHeight);
            pictureBox6.Size = new Size(panelWidth - cellWidth * 2, cellHeight); // 解决整除误差
        }
        private void PanelImages_Resize(object? sender, EventArgs e)
        {
            LayoutImages();
        }


        public void Log(string message)
        {
            lock (locklog)
            {
                string logEntry = $"{DateTime.Now}: {message}{Environment.NewLine}";

                // 将日志追加到文本文件中
                File.AppendAllText(logFilePath, logEntry);

                // 将日志添加到 TextBox 控件中
                text_Log.AppendText(logEntry);
            }
        }
        public void ShowImage(PictureBox picturebox, string picturepath)
        {
            try
            {
                byte[] fileBytes = File.ReadAllBytes(picturepath);
                MemoryStream ms = new MemoryStream(fileBytes);
                Image image = Image.FromStream(ms);
                picturebox.Image = image;
            }
            catch (Exception ex)
            {
                Log("无此展示图片");
            }
        }

        private void InitComboBox()
        {
            comboBox1.Items.AddRange(new[] { "相机1", "相机2", "相机3", "相机4", "相机5", "相机6" });
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.SelectedIndex = -1;
        }
        private void InitCameraPictureBoxMap()
        {
            _cameraPictureBoxMap = new Dictionary<string, PictureBox>()
            {
                { "相机1", pictureBox1 },
                { "相机2", pictureBox2 },
                { "相机3", pictureBox3 },
                { "相机4", pictureBox4 },
                { "相机5", pictureBox5 },
                { "相机6", pictureBox6 }
            };
        }


        /// <summary>
        /// 选择文件按钮点击事件
        /// </summary>
        private void button1_Click(object sender, EventArgs e)
        {
            // 校验相机选择
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("未选择相机，请选择", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBox1.Focus();
                return;
            }

            string selectedCamera = comboBox1.SelectedItem.ToString();
            // 获取当前相机需要选择的图片数量
            int requiredCount = selectedCamera switch
            {
                "相机1" => 5,
                "相机2" => 1,
                _ => 1 // 相机3-6默认选1张
            };

            // 清空当前相机的旧路径（可选：保留则注释）
            _cameraImagePaths[selectedCamera].Clear();
            // 选择指定数量的图片
            SelectImageFiles(selectedCamera, requiredCount);
            // 显示当前相机对应PictureBox的最后一张图片
            ShowLastImageOfCamera(selectedCamera);
        }

        /// <summary>
        /// 为指定相机选择指定数量的.jpg文件
        /// </summary>
        private void SelectImageFiles(string cameraName, int requiredCount)
        {
            while (_cameraImagePaths[cameraName].Count < requiredCount)
            {
                using (OpenFileDialog ofd = new OpenFileDialog())
                {
                    ofd.Filter = "JPG图片|*.jpg|所有文件|*.*";
                    ofd.Title = $"[{cameraName}] 请选择第{_cameraImagePaths[cameraName].Count + 1}张图片（共需{requiredCount}张）";
                    ofd.RestoreDirectory = true;

                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        string filePath = ofd.FileName;
                        // 避免重复选择
                        if (!_cameraImagePaths[cameraName].Contains(filePath))
                        {
                            _cameraImagePaths[cameraName].Add(filePath);
                        }
                        else
                        {
                            MessageBox.Show("该文件已选择，换一张试试~", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    else
                    {
                        MessageBox.Show("取消选择", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        break;
                    }
                }
            }

            // 数量校验
            if (_cameraImagePaths[cameraName].Count < requiredCount)
            {
                MessageBox.Show($"[{cameraName}] 仅选择了{_cameraImagePaths[cameraName].Count}张，不足{requiredCount}张", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _cameraImagePaths[cameraName].Clear();
            }
        }

        /// <summary>
        /// 核心修改：根据相机找到对应PictureBox，显示最后一张图片
        /// </summary>
        private void ShowLastImageOfCamera(string cameraName)
        {
            // 1. 校验当前相机是否有图片路径
            if (_cameraImagePaths[cameraName].Count == 0) return;

            // 2. 根据相机名称获取对应的PictureBox（一一对应）
            if (!_cameraPictureBoxMap.TryGetValue(cameraName, out PictureBox targetPb))
            {
                MessageBox.Show($"未找到{cameraName}对应的PictureBox", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 3. 取当前相机路径列表的最后一张图片
            string lastImagePath = _cameraImagePaths[cameraName][^1]; // C#8.0+ 最后一个元素
            // 4. 显示到对应PictureBox
            ShowImage(targetPb, lastImagePath);
        }

    }
}
