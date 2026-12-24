using QLHuyChuong;

ApplicationConfiguration.Initialize();
Application.ThreadException += (_, e) => MessageBox.Show("Lỗi: " + e.Exception.Message);
Application.Run(new MainForm());
