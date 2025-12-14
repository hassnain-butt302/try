namespace SnakeGame
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(600, 420);
            this.Name = "Form1";
            this.Text = "Snake Game - C#";
            this.DoubleBuffered = true;
            this.ResumeLayout(false);
        }
    }
}