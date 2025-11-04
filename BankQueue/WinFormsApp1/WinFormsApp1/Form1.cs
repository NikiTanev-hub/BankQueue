using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using WinFormsApp1;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        Queue<Client> queue = new Queue<Client>();
        Client currentClient = null;
        Random random = new Random();
        int remainingTime = 0;

        public Form1()
        {
            InitializeComponent();
        }
        
        private void Form1_Load(object sender, EventArgs e)
        {
            // Зареждане на фонова картинка
            SetBackgroundImageFull("C:\\BankQueue\\background.png");
        }
        
        private void btnAddClient_Click(object sender, EventArgs e)
        {
            string name = "Client Number: " + (queue.Count + 1 + (currentClient != null ? 1 : 0));
            int serviceTime = random.Next(3, 8);
            queue.Enqueue(new Client(name, serviceTime));

            UpdateQueueList();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (currentClient == null && queue.Count > 0)
            {
                NextClient();
                timerService.Start();
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            timerService.Stop();
        }

        private void timerService_Tick(object sender, EventArgs e)
        {
            if (currentClient != null)
            {
                remainingTime--;
                lblTimer.Text = $"Time left: {remainingTime}s";

                if (remainingTime <= 0)
                {
                    currentClient = null;

                    if (queue.Count > 0)
                        NextClient();
                    else
                    {
                        lblCurrentClient.Text = "No client";
                        lblTimer.Text = "";
                        timerService.Stop();
                    }
                }
            }
        }

        private void NextClient()
        {
            currentClient = queue.Dequeue();
            remainingTime = currentClient.ServiceTime;
            lblCurrentClient.Text = currentClient.Name;

            UpdateQueueList();
        }

        private void UpdateQueueList()
        {
            IistQueue.Items.Clear();
            foreach (var client in queue)
                IistQueue.Items.Add(client.Name);
        }

        public void SetBackgroundImageFull(string imagePath)
        {
            try
            {
                Image original = Image.FromFile(imagePath);

                float formRatio = (float)this.Width / this.Height;
                float imageRatio = (float)original.Width / original.Height;

                Rectangle cropRect;

                if (imageRatio > formRatio)
                {
                    int newWidth = (int)(original.Height * formRatio);
                    cropRect = new Rectangle((original.Width - newWidth) / 2, 0, newWidth, original.Height);
                }
                else
                {
                    int newHeight = (int)(original.Width / formRatio);
                    cropRect = new Rectangle(0, (original.Height - newHeight) / 2, original.Width, newHeight);
                }

                Bitmap cropped = new Bitmap(cropRect.Width, cropRect.Height);
                using (Graphics g = Graphics.FromImage(cropped))
                {
                    g.DrawImage(original, 0, 0, cropRect, GraphicsUnit.Pixel);
                }

                this.BackgroundImage = cropped;
                this.BackgroundImageLayout = ImageLayout.Stretch;
            }
            catch
            {
                // Ако картинката не се зареди, просто няма фон
            }
        }
    }

    public class Client
    {
        public string Name { get; set; }
        public int ServiceTime { get; set; }
        public Client(string name, int time)
        {
            Name = name;
            ServiceTime = time;
        }
    }
}
/*
[Добави клиент]--->queue.Enqueue(new Client)
                           |
                           v
                   [IistQueue обновява]
|
                           v
[Стартирай]--->NextClient()--->currentClient = queue.Dequeue()
                           |
                           v
                 remainingTime = currentClient.ServiceTime
                           |
                           v
                  timerService.Start()
                           |
           -------------------------------
           |                             |
           v                             v
  timerService.Tick()[Стоп]
           |
           v
    remainingTime--
           |
           v
   remainingTime <= 0 ?
       /         \
      Да Не
     /              \
NextClient()        Продължава
или ако queue е
празна -> спира Timer
*/
