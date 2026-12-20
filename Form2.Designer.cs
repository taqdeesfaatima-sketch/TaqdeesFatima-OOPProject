
namespace gameProject
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.btnstart = new System.Windows.Forms.Button();
            this.picLoading = new System.Windows.Forms.PictureBox();
            this.picGameStarted = new System.Windows.Forms.PictureBox();
            this.timerLoading = new System.Windows.Forms.Timer(this.components);
            this.timerGameStarted = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picGameStarted)).BeginInit();
            this.SuspendLayout();
            // 
            // picLogo
            // 
            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Image = global::gameProject.Properties.Resources.gamename;
            this.picLogo.Location = new System.Drawing.Point(319, 70);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(520, 318);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picLogo.TabIndex = 0;
            this.picLogo.TabStop = false;
            // 
            // btnstart
            // 
            this.btnstart.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnstart.Font = new System.Drawing.Font("Algerian", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnstart.Location = new System.Drawing.Point(475, 492);
            this.btnstart.Name = "btnstart";
            this.btnstart.Size = new System.Drawing.Size(237, 69);
            this.btnstart.TabIndex = 1;
            this.btnstart.Text = "START GAME";
            this.btnstart.UseVisualStyleBackColor = false;
            this.btnstart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // picLoading
            // 
            this.picLoading.BackColor = System.Drawing.Color.Transparent;
            this.picLoading.Image = global::gameProject.Properties.Resources.loading;
            this.picLoading.Location = new System.Drawing.Point(383, 96);
            this.picLoading.Name = "picLoading";
            this.picLoading.Size = new System.Drawing.Size(456, 266);
            this.picLoading.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picLoading.TabIndex = 2;
            this.picLoading.TabStop = false;
            this.picLoading.Visible = false;
            // 
            // picGameStarted
            // 
            this.picGameStarted.BackColor = System.Drawing.Color.Transparent;
            this.picGameStarted.Image = global::gameProject.Properties.Resources.startlogo1;
            this.picGameStarted.Location = new System.Drawing.Point(300, 70);
            this.picGameStarted.Name = "picGameStarted";
            this.picGameStarted.Size = new System.Drawing.Size(600, 300);
            this.picGameStarted.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picGameStarted.TabIndex = 3;
            this.picGameStarted.TabStop = false;
            this.picGameStarted.Visible = false;
            // 
            // timerLoading
            // 
            this.timerLoading.Interval = 3000;
            this.timerLoading.Tick += new System.EventHandler(this.timerLoading_Tick);
            // 
            // timerGameStarted
            // 
            this.timerGameStarted.Interval = 2000;
            this.timerGameStarted.Tick += new System.EventHandler(this.timerGameStarted_Tick);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.IndianRed;
            this.BackgroundImage = global::gameProject.Properties.Resources.background;
            this.ClientSize = new System.Drawing.Size(1119, 652);
            this.Controls.Add(this.picGameStarted);
            this.Controls.Add(this.picLoading);
            this.Controls.Add(this.btnstart);
            this.Controls.Add(this.picLogo);
            this.Name = "Form2";
            this.Text = "GALAXY STRIKE";
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLoading)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picGameStarted)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Button btnstart;
        private System.Windows.Forms.PictureBox picLoading;
        private System.Windows.Forms.PictureBox picGameStarted;

        private System.Windows.Forms.Timer timerLoading;
        private System.Windows.Forms.Timer timerGameStarted;
    }
}
