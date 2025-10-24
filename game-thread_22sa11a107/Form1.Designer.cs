namespace game_thread_22sa11a107
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.redCar = new System.Windows.Forms.Button();
            this.yelCar = new System.Windows.Forms.Button();
            this.blueCar = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lbP3 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lbP2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lbP1 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btStart = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // redCar
            // 
            this.redCar.Image = ((System.Drawing.Image)(resources.GetObject("redCar.Image")));
            this.redCar.Location = new System.Drawing.Point(29, 12);
            this.redCar.Name = "redCar";
            this.redCar.Size = new System.Drawing.Size(250, 88);
            this.redCar.TabIndex = 0;
            this.redCar.UseVisualStyleBackColor = true;
            // 
            // yelCar
            // 
            this.yelCar.Image = ((System.Drawing.Image)(resources.GetObject("yelCar.Image")));
            this.yelCar.Location = new System.Drawing.Point(29, 118);
            this.yelCar.Name = "yelCar";
            this.yelCar.Size = new System.Drawing.Size(250, 97);
            this.yelCar.TabIndex = 1;
            this.yelCar.UseVisualStyleBackColor = true;
            // 
            // blueCar
            // 
            this.blueCar.Image = ((System.Drawing.Image)(resources.GetObject("blueCar.Image")));
            this.blueCar.Location = new System.Drawing.Point(29, 232);
            this.blueCar.Name = "blueCar";
            this.blueCar.Size = new System.Drawing.Size(250, 92);
            this.blueCar.TabIndex = 2;
            this.blueCar.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lbP3);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.lbP2);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.lbP1);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.btStart);
            this.groupBox1.Location = new System.Drawing.Point(0, 353);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1216, 155);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            // 
            // lbP3
            // 
            this.lbP3.AutoSize = true;
            this.lbP3.Location = new System.Drawing.Point(989, 71);
            this.lbP3.Name = "lbP3";
            this.lbP3.Size = new System.Drawing.Size(18, 20);
            this.lbP3.TabIndex = 8;
            this.lbP3.Text = "0";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(926, 71);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(69, 20);
            this.label5.TabIndex = 7;
            this.label5.Text = "Player 3:";
            // 
            // lbP2
            // 
            this.lbP2.AutoSize = true;
            this.lbP2.Location = new System.Drawing.Point(679, 71);
            this.lbP2.Name = "lbP2";
            this.lbP2.Size = new System.Drawing.Size(18, 20);
            this.lbP2.TabIndex = 6;
            this.lbP2.Text = "0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(616, 71);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(69, 20);
            this.label3.TabIndex = 5;
            this.label3.Text = "Player 2:";
            // 
            // lbP1
            // 
            this.lbP1.Location = new System.Drawing.Point(352, 71);
            this.lbP1.Name = "lbP1";
            this.lbP1.Size = new System.Drawing.Size(51, 20);
            this.lbP1.TabIndex = 0;
            this.lbP1.Text = "0";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(288, 71);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 20);
            this.label1.TabIndex = 4;
            this.label1.Text = "Player 1:";
            // 
            // btStart
            // 
            this.btStart.Image = ((System.Drawing.Image)(resources.GetObject("btStart.Image")));
            this.btStart.Location = new System.Drawing.Point(29, 18);
            this.btStart.Name = "btStart";
            this.btStart.Size = new System.Drawing.Size(163, 126);
            this.btStart.TabIndex = 3;
            this.btStart.UseVisualStyleBackColor = true;
            this.btStart.Click += new System.EventHandler(this.button4_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1215, 509);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.blueCar);
            this.Controls.Add(this.yelCar);
            this.Controls.Add(this.redCar);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Game Racing With Thread";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Button redCar;
        private System.Windows.Forms.Button yelCar;
        private System.Windows.Forms.Button blueCar;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lbP3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lbP2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lbP1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btStart;
    }
}

