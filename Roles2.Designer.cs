namespace Pandemic
{
    partial class Roles2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Roles2));
            this.Player1 = new System.Windows.Forms.TextBox();
            this.Player2 = new System.Windows.Forms.TextBox();
            this.Player1title = new System.Windows.Forms.Label();
            this.Player2title = new System.Windows.Forms.Label();
            this.Player2role = new System.Windows.Forms.ComboBox();
            this.variablesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.Next = new System.Windows.Forms.Button();
            this.Player1role = new System.Windows.Forms.ComboBox();
            this.Quit = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.variablesBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // Player1
            // 
            this.Player1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Player1.Location = new System.Drawing.Point(114, 127);
            this.Player1.Multiline = true;
            this.Player1.Name = "Player1";
            this.Player1.Size = new System.Drawing.Size(205, 49);
            this.Player1.TabIndex = 0;
            // 
            // Player2
            // 
            this.Player2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Player2.Location = new System.Drawing.Point(531, 127);
            this.Player2.Multiline = true;
            this.Player2.Name = "Player2";
            this.Player2.Size = new System.Drawing.Size(205, 49);
            this.Player2.TabIndex = 1;
            // 
            // Player1title
            // 
            this.Player1title.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Player1title.AutoSize = true;
            this.Player1title.BackColor = System.Drawing.Color.Transparent;
            this.Player1title.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Player1title.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Player1title.Location = new System.Drawing.Point(144, 71);
            this.Player1title.Name = "Player1title";
            this.Player1title.Size = new System.Drawing.Size(146, 40);
            this.Player1title.TabIndex = 2;
            this.Player1title.Text = "Player1";
            // 
            // Player2title
            // 
            this.Player2title.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Player2title.AutoSize = true;
            this.Player2title.BackColor = System.Drawing.Color.Transparent;
            this.Player2title.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Player2title.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Player2title.Location = new System.Drawing.Point(561, 71);
            this.Player2title.Name = "Player2title";
            this.Player2title.Size = new System.Drawing.Size(146, 40);
            this.Player2title.TabIndex = 3;
            this.Player2title.Text = "Player2";
            // 
            // Player2role
            // 
            this.Player2role.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Player2role.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Player2role.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Player2role.FormattingEnabled = true;
            this.Player2role.Location = new System.Drawing.Point(479, 216);
            this.Player2role.Name = "Player2role";
            this.Player2role.Size = new System.Drawing.Size(309, 45);
            this.Player2role.TabIndex = 5;
            this.Player2role.Enter += new System.EventHandler(this.Player2role_Enter);
            // 
            // Next
            // 
            this.Next.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Next.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Next.Location = new System.Drawing.Point(309, 345);
            this.Next.Name = "Next";
            this.Next.Size = new System.Drawing.Size(222, 70);
            this.Next.TabIndex = 6;
            this.Next.Text = "Next";
            this.Next.UseVisualStyleBackColor = true;
            this.Next.Click += new System.EventHandler(this.Next_Click);
            // 
            // Player1role
            // 
            this.Player1role.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Player1role.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Player1role.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Player1role.FormattingEnabled = true;
            this.Player1role.Location = new System.Drawing.Point(64, 216);
            this.Player1role.Name = "Player1role";
            this.Player1role.Size = new System.Drawing.Size(309, 45);
            this.Player1role.TabIndex = 7;
            this.Player1role.Enter += new System.EventHandler(this.Player1role_Enter);
            this.Player1role.Leave += new System.EventHandler(this.Player1role_Leave);
            // 
            // Quit
            // 
            this.Quit.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Quit.AutoSize = true;
            this.Quit.BackColor = System.Drawing.Color.White;
            this.Quit.Font = new System.Drawing.Font("Microsoft Sans Serif", 28F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Quit.Location = new System.Drawing.Point(643, 412);
            this.Quit.Name = "Quit";
            this.Quit.Size = new System.Drawing.Size(145, 74);
            this.Quit.TabIndex = 8;
            this.Quit.Text = "Quit";
            this.Quit.UseVisualStyleBackColor = false;
            this.Quit.Click += new System.EventHandler(this.Quit_Click);
            // 
            // Roles2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(834, 516);
            this.Controls.Add(this.Quit);
            this.Controls.Add(this.Player1role);
            this.Controls.Add(this.Next);
            this.Controls.Add(this.Player2role);
            this.Controls.Add(this.Player2title);
            this.Controls.Add(this.Player1title);
            this.Controls.Add(this.Player2);
            this.Controls.Add(this.Player1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Roles2";
            this.Text = "Roles";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.variablesBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox Player1;
        private System.Windows.Forms.TextBox Player2;
        private System.Windows.Forms.Label Player1title;
        private System.Windows.Forms.Label Player2title;
        private System.Windows.Forms.ComboBox Player2role;
        private System.Windows.Forms.Button Next;
        private System.Windows.Forms.ComboBox Player1role;
        private System.Windows.Forms.Button Quit;
        private System.Windows.Forms.BindingSource variablesBindingSource;
    }
}