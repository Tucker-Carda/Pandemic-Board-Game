namespace Pandemic
{
    partial class SelectScreen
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SelectScreen));
            this.Player = new System.Windows.Forms.Label();
            this.Epidemic = new System.Windows.Forms.Label();
            this.Next = new System.Windows.Forms.Button();
            this.players = new System.Windows.Forms.ComboBox();
            this.epidemics = new System.Windows.Forms.ComboBox();
            this.Quit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Player
            // 
            this.Player.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Player.AutoSize = true;
            this.Player.BackColor = System.Drawing.Color.Transparent;
            this.Player.Font = new System.Drawing.Font("Microsoft Sans Serif", 26F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Player.ForeColor = System.Drawing.Color.White;
            this.Player.Location = new System.Drawing.Point(225, 140);
            this.Player.Name = "Player";
            this.Player.Size = new System.Drawing.Size(198, 59);
            this.Player.TabIndex = 2;
            this.Player.Text = "Players";
            // 
            // Epidemic
            // 
            this.Epidemic.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Epidemic.AutoSize = true;
            this.Epidemic.BackColor = System.Drawing.Color.Transparent;
            this.Epidemic.Font = new System.Drawing.Font("Microsoft Sans Serif", 26F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Epidemic.ForeColor = System.Drawing.Color.White;
            this.Epidemic.Location = new System.Drawing.Point(159, 252);
            this.Epidemic.Name = "Epidemic";
            this.Epidemic.Size = new System.Drawing.Size(264, 59);
            this.Epidemic.TabIndex = 3;
            this.Epidemic.Text = "Epidemics";
            // 
            // Next
            // 
            this.Next.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Next.BackColor = System.Drawing.Color.Transparent;
            this.Next.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Next.Location = new System.Drawing.Point(376, 399);
            this.Next.Name = "Next";
            this.Next.Size = new System.Drawing.Size(154, 55);
            this.Next.TabIndex = 4;
            this.Next.Text = "Next";
            this.Next.UseVisualStyleBackColor = false;
            this.Next.Click += new System.EventHandler(this.Next_Click);
            // 
            // players
            // 
            this.players.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.players.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.players.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.players.FormattingEnabled = true;
            this.players.Items.AddRange(new object[] {
            "2",
            "3",
            "4"});
            this.players.Location = new System.Drawing.Point(456, 148);
            this.players.Name = "players";
            this.players.Size = new System.Drawing.Size(141, 54);
            this.players.Sorted = true;
            this.players.TabIndex = 5;
            // 
            // epidemics
            // 
            this.epidemics.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.epidemics.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.epidemics.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.epidemics.FormattingEnabled = true;
            this.epidemics.Items.AddRange(new object[] {
            "4",
            "5",
            "6"});
            this.epidemics.Location = new System.Drawing.Point(456, 257);
            this.epidemics.Name = "epidemics";
            this.epidemics.Size = new System.Drawing.Size(141, 54);
            this.epidemics.TabIndex = 6;
            // 
            // Quit
            // 
            this.Quit.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Quit.AutoSize = true;
            this.Quit.BackColor = System.Drawing.Color.White;
            this.Quit.Font = new System.Drawing.Font("Microsoft Sans Serif", 28F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Quit.Location = new System.Drawing.Point(682, 428);
            this.Quit.Name = "Quit";
            this.Quit.Size = new System.Drawing.Size(145, 74);
            this.Quit.TabIndex = 7;
            this.Quit.Text = "Quit";
            this.Quit.UseVisualStyleBackColor = false;
            this.Quit.Click += new System.EventHandler(this.Quit_Click);
            // 
            // SelectScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(852, 527);
            this.Controls.Add(this.Quit);
            this.Controls.Add(this.epidemics);
            this.Controls.Add(this.players);
            this.Controls.Add(this.Next);
            this.Controls.Add(this.Epidemic);
            this.Controls.Add(this.Player);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "SelectScreen";
            this.Text = "SelectScreen";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label Player;
        private System.Windows.Forms.Label Epidemic;
        private System.Windows.Forms.Button Next;
        private System.Windows.Forms.ComboBox players;
        private System.Windows.Forms.ComboBox epidemics;
        private System.Windows.Forms.Button Quit;
    }
}

