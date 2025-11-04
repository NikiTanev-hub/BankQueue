namespace WinFormsApp1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private Button btnAddClient;
        private Button btnStart;
        private Button btnStop;
        private ListBox IistQueue;
        private Label lblCurrentClient;
        private Label lblTimer;
        private System.Windows.Forms.Timer timerService;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            btnAddClient = new Button();
            btnStart = new Button();
            btnStop = new Button();
            IistQueue = new ListBox();
            lblCurrentClient = new Label();
            lblTimer = new Label();
            timerService = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // btnAddClient
            // 
            btnAddClient.Location = new Point(142, 31);
            btnAddClient.Name = "btnAddClient";
            btnAddClient.Size = new Size(173, 23);
            btnAddClient.TabIndex = 5;
            btnAddClient.Text = "Add client";
            btnAddClient.UseVisualStyleBackColor = true;
            btnAddClient.Click += btnAddClient_Click;
            // 
            // btnStart
            // 
            btnStart.Location = new Point(188, 60);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(75, 23);
            btnStart.TabIndex = 4;
            btnStart.Text = "Start";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // btnStop
            // 
            btnStop.Location = new Point(188, 108);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(75, 23);
            btnStop.TabIndex = 3;
            btnStop.Text = "Stop";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += btnStop_Click;
            // 
            // IistQueue
            // 
            IistQueue.FormattingEnabled = true;
            IistQueue.ItemHeight = 15;
            IistQueue.Location = new Point(402, 31);
            IistQueue.Name = "ListQueue";
            IistQueue.Size = new Size(120, 94);
            IistQueue.TabIndex = 2;
            // 
            // lblCurrentClient
            // 
            lblCurrentClient.AutoSize = true;
            lblCurrentClient.Location = new Point(216, 313);
            lblCurrentClient.Name = "lblCurrentClient";
            lblCurrentClient.Size = new Size(85, 15);
            lblCurrentClient.TabIndex = 1;
            lblCurrentClient.Text = "No clients";
            // 
            // lblTimer
            // 
            lblTimer.AutoSize = true;
            lblTimer.Location = new Point(234, 341);
            lblTimer.Name = "lblTimer";
            lblTimer.Size = new Size(0, 15);
            lblTimer.TabIndex = 0;
            // 
            // timerService
            // 
            timerService.Interval = 1000;
            timerService.Tick += timerService_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.ChatGPT_Image_Nov_3__2025__11_03_22_AM;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(lblTimer);
            Controls.Add(lblCurrentClient);
            Controls.Add(IistQueue);
            Controls.Add(btnStop);
            Controls.Add(btnStart);
            Controls.Add(btnAddClient);
            Name = "Form1";
            Text = "Bank Queue Simulator";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
/*
 * +-----------------------------------------------------------+
|                                                           |
|                  Bank Queue Simulator                     |
|                                                           |
|  [Добави клиент]   [Стартирай]   [Стоп]                  |
|                                                           |
|                         [ListBox: IistQueue]             |
|                         ----------------               |
|                         | Client Number: 1    |          |
|                         | Client Number: 2    |          |
|                         | ...                 |          |
|                         ----------------               |
|                                                           |
|  Текущ клиент: [lblCurrentClient]                        |
|  Оставащо време: [lblTimer]                               |
|                                                           |
+-----------------------------------------------------------+

*/
