namespace Pandemic
{
    partial class Game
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Game));
            this.Quit = new System.Windows.Forms.Button();
            this.Deck = new System.Windows.Forms.ImageList(this.components);
            this.playerdeck = new System.Windows.Forms.PictureBox();
            this.Cure = new System.Windows.Forms.ImageList(this.components);
            Yellowcure = new System.Windows.Forms.PictureBox();
            Blackcure = new System.Windows.Forms.PictureBox();
            Bluecure = new System.Windows.Forms.PictureBox();
            Redcure = new System.Windows.Forms.PictureBox();
            this.Player = new System.Windows.Forms.ImageList(this.components);
            this.Player1showhide = new System.Windows.Forms.Button();
            this.Player2showhide = new System.Windows.Forms.Button();
            this.Player3showhide = new System.Windows.Forms.Button();
            this.Player4showhide = new System.Windows.Forms.Button();
            this.Cubes = new System.Windows.Forms.Button();
            this.Cubecount = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.playerdeck)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(Yellowcure)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(Blackcure)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(Bluecure)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(Redcure)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Cubecount)).BeginInit();
            this.SuspendLayout();
            // 
            // Quit
            // 
            this.Quit.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.Quit.Location = new System.Drawing.Point(278, 26);
            this.Quit.Margin = new System.Windows.Forms.Padding(2);
            this.Quit.Name = "Quit";
            this.Quit.Size = new System.Drawing.Size(59, 27);
            this.Quit.TabIndex = 0;
            this.Quit.Text = "Quit";
            this.Quit.UseVisualStyleBackColor = true;
            this.Quit.Click += new System.EventHandler(this.Quit_Click);
            // 
            // Deck
            // 
            this.Deck.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("Deck.ImageStream")));
            this.Deck.TransparentColor = System.Drawing.Color.Transparent;
            this.Deck.Images.SetKeyName(0, "Atlanta");
            this.Deck.Images.SetKeyName(1, "Baghdad");
            this.Deck.Images.SetKeyName(2, "Bangkok");
            this.Deck.Images.SetKeyName(3, "Beijing");
            this.Deck.Images.SetKeyName(4, "Bogota");
            this.Deck.Images.SetKeyName(5, "Buenos Aires");
            this.Deck.Images.SetKeyName(6, "Cairo");
            this.Deck.Images.SetKeyName(7, "Chennai");
            this.Deck.Images.SetKeyName(8, "Chicago");
            this.Deck.Images.SetKeyName(9, "Delhi");
            this.Deck.Images.SetKeyName(10, "Essen");
            this.Deck.Images.SetKeyName(11, "Ho Chi Minh City");
            this.Deck.Images.SetKeyName(12, "Hong Kong");
            this.Deck.Images.SetKeyName(13, "Istanbul");
            this.Deck.Images.SetKeyName(14, "Jakarta");
            this.Deck.Images.SetKeyName(15, "Johannesburg");
            this.Deck.Images.SetKeyName(16, "Karachi");
            this.Deck.Images.SetKeyName(17, "Khartoum");
            this.Deck.Images.SetKeyName(18, "Kinshasa");
            this.Deck.Images.SetKeyName(19, "Kolkata");
            this.Deck.Images.SetKeyName(20, "Lagos");
            this.Deck.Images.SetKeyName(21, "Lima");
            this.Deck.Images.SetKeyName(22, "London");
            this.Deck.Images.SetKeyName(23, "Los Angeles");
            this.Deck.Images.SetKeyName(24, "Madrid");
            this.Deck.Images.SetKeyName(25, "Manila");
            this.Deck.Images.SetKeyName(26, "Mexico City");
            this.Deck.Images.SetKeyName(27, "Miami");
            this.Deck.Images.SetKeyName(28, "Milan");
            this.Deck.Images.SetKeyName(29, "Montreal");
            this.Deck.Images.SetKeyName(30, "Moscow");
            this.Deck.Images.SetKeyName(31, "Mumbai");
            this.Deck.Images.SetKeyName(32, "New York");
            this.Deck.Images.SetKeyName(33, "Osaka");
            this.Deck.Images.SetKeyName(34, "Paris");
            this.Deck.Images.SetKeyName(35, "Riyadh");
            this.Deck.Images.SetKeyName(36, "San Francisco");
            this.Deck.Images.SetKeyName(37, "Santiago");
            this.Deck.Images.SetKeyName(38, "Sao Paulo");
            this.Deck.Images.SetKeyName(39, "Seoul");
            this.Deck.Images.SetKeyName(40, "Shanghai");
            this.Deck.Images.SetKeyName(41, "St. Petersburg");
            this.Deck.Images.SetKeyName(42, "Sydney");
            this.Deck.Images.SetKeyName(43, "Taipei");
            this.Deck.Images.SetKeyName(44, "Tehran");
            this.Deck.Images.SetKeyName(45, "Tokyo");
            this.Deck.Images.SetKeyName(46, "Washington");
            // 
            // playerdeck
            // 
            this.playerdeck.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.playerdeck.Image = ((System.Drawing.Image)(resources.GetObject("playerdeck.Image")));
            this.playerdeck.Location = new System.Drawing.Point(343, 272);
            this.playerdeck.Margin = new System.Windows.Forms.Padding(2);
            this.playerdeck.Name = "playerdeck";
            this.playerdeck.Size = new System.Drawing.Size(126, 143);
            this.playerdeck.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.playerdeck.TabIndex = 1;
            this.playerdeck.TabStop = false;
            // 
            // Cure
            // 
            this.Cure.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("Cure.ImageStream")));
            this.Cure.TransparentColor = System.Drawing.Color.Transparent;
            this.Cure.Images.SetKeyName(0, "black_cured");
            this.Cure.Images.SetKeyName(1, "black_eradicated");
            this.Cure.Images.SetKeyName(2, "blue_cured");
            this.Cure.Images.SetKeyName(3, "blue_eradicated");
            this.Cure.Images.SetKeyName(4, "red_cured");
            this.Cure.Images.SetKeyName(5, "red_eradicated");
            this.Cure.Images.SetKeyName(6, "yellow_cured");
            this.Cure.Images.SetKeyName(7, "yellow_eradicated");
            // 
            // Yellowcure
            // 
            Yellowcure.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            Yellowcure.Image = ((System.Drawing.Image)(resources.GetObject("Yellowcure.Image")));
            Yellowcure.InitialImage = null;
            Yellowcure.Location = new System.Drawing.Point(-5, 405);
            Yellowcure.Margin = new System.Windows.Forms.Padding(2);
            Yellowcure.Name = "Yellowcure";
            Yellowcure.Size = new System.Drawing.Size(28, 29);
            Yellowcure.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            Yellowcure.TabIndex = 2;
            Yellowcure.TabStop = false;
            Yellowcure.Visible = false;
            // 
            // Blackcure
            // 
            Blackcure.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            Blackcure.Image = ((System.Drawing.Image)(resources.GetObject("Blackcure.Image")));
            Blackcure.InitialImage = null;
            Blackcure.Location = new System.Drawing.Point(161, 405);
            Blackcure.Margin = new System.Windows.Forms.Padding(2);
            Blackcure.Name = "Blackcure";
            Blackcure.Size = new System.Drawing.Size(32, 29);
            Blackcure.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            Blackcure.TabIndex = 3;
            Blackcure.TabStop = false;
            Blackcure.Visible = false;
            // 
            // Bluecure
            // 
            Bluecure.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            Bluecure.Image = ((System.Drawing.Image)(resources.GetObject("Bluecure.Image")));
            Bluecure.InitialImage = null;
            Bluecure.Location = new System.Drawing.Point(109, 405);
            Bluecure.Margin = new System.Windows.Forms.Padding(2);
            Bluecure.Name = "Bluecure";
            Bluecure.Size = new System.Drawing.Size(32, 29);
            Bluecure.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            Bluecure.TabIndex = 4;
            Bluecure.TabStop = false;
            Bluecure.Visible = false;
            // 
            // Redcure
            // 
            Redcure.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            Redcure.Image = ((System.Drawing.Image)(resources.GetObject("Redcure.Image")));
            Redcure.InitialImage = null;
            Redcure.Location = new System.Drawing.Point(50, 405);
            Redcure.Margin = new System.Windows.Forms.Padding(2);
            Redcure.Name = "Redcure";
            Redcure.Size = new System.Drawing.Size(32, 29);
            Redcure.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            Redcure.TabIndex = 5;
            Redcure.TabStop = false;
            Redcure.Visible = false;
            // 
            // Player
            // 
            this.Player.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("Player.ImageStream")));
            this.Player.TransparentColor = System.Drawing.Color.Transparent;
            this.Player.Images.SetKeyName(0, "Contingency Planner");
            this.Player.Images.SetKeyName(1, "Dispatcher");
            this.Player.Images.SetKeyName(2, "Medic");
            this.Player.Images.SetKeyName(3, "Operations Expert");
            this.Player.Images.SetKeyName(4, "Quarantine Specialist");
            this.Player.Images.SetKeyName(5, "Researcher");
            this.Player.Images.SetKeyName(6, "Scientist");
            // 
            // Player1showhide
            // 
            this.Player1showhide.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.Player1showhide.Location = new System.Drawing.Point(348, 26);
            this.Player1showhide.Margin = new System.Windows.Forms.Padding(2);
            this.Player1showhide.Name = "Player1showhide";
            this.Player1showhide.Size = new System.Drawing.Size(59, 27);
            this.Player1showhide.TabIndex = 6;
            this.Player1showhide.Text = "Player1";
            this.Player1showhide.UseVisualStyleBackColor = true;
            this.Player1showhide.Click += new System.EventHandler(this.Player1showhide_Click);
            // 
            // Player2showhide
            // 
            this.Player2showhide.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.Player2showhide.Location = new System.Drawing.Point(410, 26);
            this.Player2showhide.Margin = new System.Windows.Forms.Padding(2);
            this.Player2showhide.Name = "Player2showhide";
            this.Player2showhide.Size = new System.Drawing.Size(59, 27);
            this.Player2showhide.TabIndex = 7;
            this.Player2showhide.Text = "Player2";
            this.Player2showhide.UseVisualStyleBackColor = true;
            this.Player2showhide.Click += new System.EventHandler(this.Player2showhide_Click);
            // 
            // Player3showhide
            // 
            this.Player3showhide.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.Player3showhide.Location = new System.Drawing.Point(348, 57);
            this.Player3showhide.Margin = new System.Windows.Forms.Padding(2);
            this.Player3showhide.Name = "Player3showhide";
            this.Player3showhide.Size = new System.Drawing.Size(59, 27);
            this.Player3showhide.TabIndex = 8;
            this.Player3showhide.Text = "Player3";
            this.Player3showhide.UseVisualStyleBackColor = true;
            this.Player3showhide.Click += new System.EventHandler(this.Player3showhide_Click);
            // 
            // Player4showhide
            // 
            this.Player4showhide.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.Player4showhide.Location = new System.Drawing.Point(410, 57);
            this.Player4showhide.Margin = new System.Windows.Forms.Padding(2);
            this.Player4showhide.Name = "Player4showhide";
            this.Player4showhide.Size = new System.Drawing.Size(59, 27);
            this.Player4showhide.TabIndex = 9;
            this.Player4showhide.Text = "Player4";
            this.Player4showhide.UseVisualStyleBackColor = true;
            this.Player4showhide.Click += new System.EventHandler(this.Player4showhide_Click);
            // 
            // Cubes
            // 
            this.Cubes.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.Cubes.Location = new System.Drawing.Point(278, 57);
            this.Cubes.Margin = new System.Windows.Forms.Padding(2);
            this.Cubes.Name = "Cubes";
            this.Cubes.Size = new System.Drawing.Size(59, 27);
            this.Cubes.TabIndex = 10;
            this.Cubes.Text = "Cubes";
            this.Cubes.UseVisualStyleBackColor = true;
            this.Cubes.Click += new System.EventHandler(this.Cubes_Click);
            // 
            // Cubecount
            // 
            this.Cubecount.AllowUserToAddRows = false;
            this.Cubecount.AllowUserToDeleteRows = false;
            this.Cubecount.AllowUserToResizeColumns = false;
            this.Cubecount.AllowUserToResizeRows = false;
            this.Cubecount.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.Cubecount.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.Cubecount.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Cubecount.Location = new System.Drawing.Point(25, 102);
            this.Cubecount.Name = "Cubecount";
            this.Cubecount.ReadOnly = true;
            this.Cubecount.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.Cubecount.Size = new System.Drawing.Size(240, 150);
            this.Cubecount.TabIndex = 11;
            this.Cubecount.Visible = false;
            // 
            // Game
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(853, 468);
            this.Controls.Add(this.Cubecount);
            this.Controls.Add(this.Cubes);
            this.Controls.Add(this.Player4showhide);
            this.Controls.Add(this.Player3showhide);
            this.Controls.Add(this.Player2showhide);
            this.Controls.Add(this.Player1showhide);
            this.Controls.Add(Redcure);
            this.Controls.Add(Bluecure);
            this.Controls.Add(Blackcure);
            this.Controls.Add(Yellowcure);
            this.Controls.Add(this.playerdeck);
            this.Controls.Add(this.Quit);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Game";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Game";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Game_Load);
            ((System.ComponentModel.ISupportInitialize)(this.playerdeck)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(Yellowcure)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(Blackcure)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(Bluecure)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(Redcure)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Cubecount)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button Quit;
        private System.Windows.Forms.ImageList Deck;
        private System.Windows.Forms.PictureBox playerdeck;
        private System.Windows.Forms.ImageList Cure;
        public static System.Windows.Forms.PictureBox Yellowcure;
        public static System.Windows.Forms.PictureBox Blackcure;
        public static System.Windows.Forms.PictureBox Bluecure;
        public static System.Windows.Forms.PictureBox Redcure;
        private System.Windows.Forms.ImageList Player;
        private System.Windows.Forms.Button Player1showhide;
        private System.Windows.Forms.Button Player2showhide;
        private System.Windows.Forms.Button Player3showhide;
        private System.Windows.Forms.Button Player4showhide;
        private System.Windows.Forms.Button Cubes;
        private System.Windows.Forms.DataGridView Cubecount;
    }
}