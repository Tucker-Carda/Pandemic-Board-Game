namespace Pandemic
{
    partial class Player1window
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Player1window));
            this.Card1 = new System.Windows.Forms.PictureBox();
            this.Card2 = new System.Windows.Forms.PictureBox();
            this.Card3 = new System.Windows.Forms.PictureBox();
            this.Card4 = new System.Windows.Forms.PictureBox();
            this.Card5 = new System.Windows.Forms.PictureBox();
            this.Card6 = new System.Windows.Forms.PictureBox();
            this.Card7 = new System.Windows.Forms.PictureBox();
            this.Deck = new System.Windows.Forms.ImageList(this.components);
            this.Actions = new System.Windows.Forms.ComboBox();
            this.Actionlabel = new System.Windows.Forms.Label();
            this.Doaction = new System.Windows.Forms.Button();
            this.Go = new System.Windows.Forms.ComboBox();
            this.MoveLbl = new System.Windows.Forms.Label();
            this.Currentlocation = new System.Windows.Forms.Label();
            this.Locations = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.CurrentStations = new System.Windows.Forms.ComboBox();
            this.Actionsleft = new System.Windows.Forms.Label();
            this.ActAmount = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.Card1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Card2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Card3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Card4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Card5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Card6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Card7)).BeginInit();
            this.SuspendLayout();
            // 
            // Card1
            // 
            this.Card1.Location = new System.Drawing.Point(44, 40);
            this.Card1.Name = "Card1";
            this.Card1.Size = new System.Drawing.Size(144, 200);
            this.Card1.TabIndex = 0;
            this.Card1.TabStop = false;
            // 
            // Card2
            // 
            this.Card2.Location = new System.Drawing.Point(194, 40);
            this.Card2.Name = "Card2";
            this.Card2.Size = new System.Drawing.Size(144, 200);
            this.Card2.TabIndex = 1;
            this.Card2.TabStop = false;
            // 
            // Card3
            // 
            this.Card3.Location = new System.Drawing.Point(344, 40);
            this.Card3.Name = "Card3";
            this.Card3.Size = new System.Drawing.Size(144, 200);
            this.Card3.TabIndex = 2;
            this.Card3.TabStop = false;
            // 
            // Card4
            // 
            this.Card4.Location = new System.Drawing.Point(494, 40);
            this.Card4.Name = "Card4";
            this.Card4.Size = new System.Drawing.Size(144, 200);
            this.Card4.TabIndex = 3;
            this.Card4.TabStop = false;
            // 
            // Card5
            // 
            this.Card5.Location = new System.Drawing.Point(644, 40);
            this.Card5.Name = "Card5";
            this.Card5.Size = new System.Drawing.Size(144, 200);
            this.Card5.TabIndex = 4;
            this.Card5.TabStop = false;
            // 
            // Card6
            // 
            this.Card6.Location = new System.Drawing.Point(794, 40);
            this.Card6.Name = "Card6";
            this.Card6.Size = new System.Drawing.Size(144, 200);
            this.Card6.TabIndex = 5;
            this.Card6.TabStop = false;
            // 
            // Card7
            // 
            this.Card7.Location = new System.Drawing.Point(944, 40);
            this.Card7.Name = "Card7";
            this.Card7.Size = new System.Drawing.Size(144, 200);
            this.Card7.TabIndex = 6;
            this.Card7.TabStop = false;
            // 
            // Deck
            // 
            this.Deck.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("Deck.ImageStream")));
            this.Deck.TransparentColor = System.Drawing.Color.Transparent;
            this.Deck.Images.SetKeyName(0, "Algiers");
            this.Deck.Images.SetKeyName(1, "Atlanta");
            this.Deck.Images.SetKeyName(2, "Baghdad");
            this.Deck.Images.SetKeyName(3, "Bangkok");
            this.Deck.Images.SetKeyName(4, "Beijing");
            this.Deck.Images.SetKeyName(5, "Bogota");
            this.Deck.Images.SetKeyName(6, "Buenos Aires");
            this.Deck.Images.SetKeyName(7, "Cairo");
            this.Deck.Images.SetKeyName(8, "Chennai");
            this.Deck.Images.SetKeyName(9, "Chicago");
            this.Deck.Images.SetKeyName(10, "Delhi");
            this.Deck.Images.SetKeyName(11, "Essen");
            this.Deck.Images.SetKeyName(12, "Ho Chi Minh City");
            this.Deck.Images.SetKeyName(13, "Hong Kong");
            this.Deck.Images.SetKeyName(14, "Istanbul");
            this.Deck.Images.SetKeyName(15, "Jakarta");
            this.Deck.Images.SetKeyName(16, "Johannesburg");
            this.Deck.Images.SetKeyName(17, "Karachi");
            this.Deck.Images.SetKeyName(18, "Khartoum");
            this.Deck.Images.SetKeyName(19, "Kinshasa");
            this.Deck.Images.SetKeyName(20, "Kolkata");
            this.Deck.Images.SetKeyName(21, "Lagos");
            this.Deck.Images.SetKeyName(22, "Lima");
            this.Deck.Images.SetKeyName(23, "London");
            this.Deck.Images.SetKeyName(24, "Los Angeles");
            this.Deck.Images.SetKeyName(25, "Madrid");
            this.Deck.Images.SetKeyName(26, "Manila");
            this.Deck.Images.SetKeyName(27, "Mexico City");
            this.Deck.Images.SetKeyName(28, "Miami");
            this.Deck.Images.SetKeyName(29, "Milan");
            this.Deck.Images.SetKeyName(30, "Montreal");
            this.Deck.Images.SetKeyName(31, "Moscow");
            this.Deck.Images.SetKeyName(32, "Mumbai");
            this.Deck.Images.SetKeyName(33, "New York");
            this.Deck.Images.SetKeyName(34, "Osaka");
            this.Deck.Images.SetKeyName(35, "Paris");
            this.Deck.Images.SetKeyName(36, "Riyadh");
            this.Deck.Images.SetKeyName(37, "San Francisco");
            this.Deck.Images.SetKeyName(38, "Santiago");
            this.Deck.Images.SetKeyName(39, "Sao Paulo");
            this.Deck.Images.SetKeyName(40, "Seoul");
            this.Deck.Images.SetKeyName(41, "Shanghai");
            this.Deck.Images.SetKeyName(42, "St. Petersburg");
            this.Deck.Images.SetKeyName(43, "Sydney");
            this.Deck.Images.SetKeyName(44, "Taipei");
            this.Deck.Images.SetKeyName(45, "Tehran");
            this.Deck.Images.SetKeyName(46, "Tokyo");
            this.Deck.Images.SetKeyName(47, "Washington");
            this.Deck.Images.SetKeyName(48, "Airlift");
            this.Deck.Images.SetKeyName(49, "Forecast");
            this.Deck.Images.SetKeyName(50, "Government Grant");
            this.Deck.Images.SetKeyName(51, "One Quiet Night");
            this.Deck.Images.SetKeyName(52, "Resilient Population");
            // 
            // Actions
            // 
            this.Actions.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Actions.FormattingEnabled = true;
            this.Actions.Location = new System.Drawing.Point(69, 325);
            this.Actions.Name = "Actions";
            this.Actions.Size = new System.Drawing.Size(206, 28);
            this.Actions.TabIndex = 7;
            this.Actions.Enter += new System.EventHandler(this.Actions_Enter);
            // 
            // Actionlabel
            // 
            this.Actionlabel.AutoSize = true;
            this.Actionlabel.Location = new System.Drawing.Point(136, 278);
            this.Actionlabel.Name = "Actionlabel";
            this.Actionlabel.Size = new System.Drawing.Size(62, 20);
            this.Actionlabel.TabIndex = 8;
            this.Actionlabel.Text = "Actions";
            // 
            // Doaction
            // 
            this.Doaction.Location = new System.Drawing.Point(722, 318);
            this.Doaction.Name = "Doaction";
            this.Doaction.Size = new System.Drawing.Size(158, 42);
            this.Doaction.TabIndex = 9;
            this.Doaction.Text = "Do Action";
            this.Doaction.UseVisualStyleBackColor = true;
            this.Doaction.Click += new System.EventHandler(this.Doaction_Click);
            // 
            // Go
            // 
            this.Go.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Go.FormattingEnabled = true;
            this.Go.Location = new System.Drawing.Point(344, 325);
            this.Go.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Go.Name = "Go";
            this.Go.Size = new System.Drawing.Size(252, 28);
            this.Go.TabIndex = 10;
            this.Go.Enter += new System.EventHandler(this.Go_Enter);
            // 
            // MoveLbl
            // 
            this.MoveLbl.AutoSize = true;
            this.MoveLbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MoveLbl.Location = new System.Drawing.Point(352, 278);
            this.MoveLbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.MoveLbl.Name = "MoveLbl";
            this.MoveLbl.Size = new System.Drawing.Size(229, 25);
            this.MoveLbl.TabIndex = 11;
            this.MoveLbl.Text = "Where do you want to go";
            // 
            // Currentlocation
            // 
            this.Currentlocation.AutoSize = true;
            this.Currentlocation.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Currentlocation.Location = new System.Drawing.Point(62, 425);
            this.Currentlocation.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Currentlocation.Name = "Currentlocation";
            this.Currentlocation.Size = new System.Drawing.Size(292, 37);
            this.Currentlocation.TabIndex = 12;
            this.Currentlocation.Text = "Current Location = ";
            // 
            // Locations
            // 
            this.Locations.AutoSize = true;
            this.Locations.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Locations.Location = new System.Drawing.Point(338, 425);
            this.Locations.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Locations.Name = "Locations";
            this.Locations.Size = new System.Drawing.Size(105, 33);
            this.Locations.TabIndex = 13;
            this.Locations.Text = "Atlanta";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(62, 463);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(430, 37);
            this.label1.TabIndex = 14;
            this.label1.Text = "Current Research Stations = ";
            // 
            // CurrentStations
            // 
            this.CurrentStations.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CurrentStations.FormattingEnabled = true;
            this.CurrentStations.Location = new System.Drawing.Point(504, 469);
            this.CurrentStations.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.CurrentStations.Name = "CurrentStations";
            this.CurrentStations.Size = new System.Drawing.Size(180, 28);
            this.CurrentStations.TabIndex = 15;
            // 
            // Actionsleft
            // 
            this.Actionsleft.AutoSize = true;
            this.Actionsleft.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Actionsleft.Location = new System.Drawing.Point(62, 386);
            this.Actionsleft.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Actionsleft.Name = "Actionsleft";
            this.Actionsleft.Size = new System.Drawing.Size(160, 37);
            this.Actionsleft.TabIndex = 16;
            this.Actionsleft.Text = "Actions = ";
            // 
            // ActAmount
            // 
            this.ActAmount.AutoSize = true;
            this.ActAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ActAmount.Location = new System.Drawing.Point(216, 386);
            this.ActAmount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.ActAmount.Name = "ActAmount";
            this.ActAmount.Size = new System.Drawing.Size(35, 37);
            this.ActAmount.TabIndex = 17;
            this.ActAmount.Text = "0";
            // 
            // Player1window
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1149, 602);
            this.Controls.Add(this.ActAmount);
            this.Controls.Add(this.Actionsleft);
            this.Controls.Add(this.CurrentStations);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Locations);
            this.Controls.Add(this.Currentlocation);
            this.Controls.Add(this.MoveLbl);
            this.Controls.Add(this.Go);
            this.Controls.Add(this.Doaction);
            this.Controls.Add(this.Actionlabel);
            this.Controls.Add(this.Actions);
            this.Controls.Add(this.Card7);
            this.Controls.Add(this.Card6);
            this.Controls.Add(this.Card5);
            this.Controls.Add(this.Card4);
            this.Controls.Add(this.Card3);
            this.Controls.Add(this.Card2);
            this.Controls.Add(this.Card1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "Player1window";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Player1window";
            this.Load += new System.EventHandler(this.Player1window_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Card1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Card2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Card3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Card4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Card5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Card6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Card7)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox Card1;
        private System.Windows.Forms.PictureBox Card2;
        private System.Windows.Forms.PictureBox Card3;
        private System.Windows.Forms.PictureBox Card4;
        private System.Windows.Forms.PictureBox Card5;
        private System.Windows.Forms.PictureBox Card6;
        private System.Windows.Forms.PictureBox Card7;
        private System.Windows.Forms.ImageList Deck;
        private System.Windows.Forms.ComboBox Actions;
        private System.Windows.Forms.Label Actionlabel;
        private System.Windows.Forms.Button Doaction;
        private System.Windows.Forms.ComboBox Go;
        private System.Windows.Forms.Label MoveLbl;
        private System.Windows.Forms.Label Currentlocation;
        private System.Windows.Forms.Label Locations;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox CurrentStations;
        private System.Windows.Forms.Label Actionsleft;
        private System.Windows.Forms.Label ActAmount;
    }
}