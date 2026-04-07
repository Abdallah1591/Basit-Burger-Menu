namespace FastBurgerMenu
{
    partial class BurgerMenu
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtBxName = new TextBox();
            groupBox1 = new GroupBox();
            RdBtnSmash = new RadioButton();
            RdBtnChicken = new RadioButton();
            RdBtnBeef = new RadioButton();
            RdBtnSteak = new RadioButton();
            groupBox2 = new GroupBox();
            ChkBxEgg = new CheckBox();
            ChkBxBacon = new CheckBox();
            ChkBxMushroom = new CheckBox();
            ChkBxCheese = new CheckBox();
            groupBox3 = new GroupBox();
            ChkBxWater = new CheckBox();
            ChkBxCola = new CheckBox();
            ChkBxNugget = new CheckBox();
            ChkBxFries = new CheckBox();
            btnOrderAdd = new Button();
            lstBxOrders = new ListBox();
            btnRecevied = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Location = new Point(30, 17);
            label1.Name = "label1";
            label1.Size = new Size(95, 31);
            label1.TabIndex = 0;
            label1.Text = "Name : ";
            // 
            // txtBxName
            // 
            txtBxName.Location = new Point(120, 14);
            txtBxName.Name = "txtBxName";
            txtBxName.Size = new Size(187, 38);
            txtBxName.TabIndex = 1;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Transparent;
            groupBox1.Controls.Add(RdBtnSmash);
            groupBox1.Controls.Add(RdBtnChicken);
            groupBox1.Controls.Add(RdBtnBeef);
            groupBox1.Controls.Add(RdBtnSteak);
            groupBox1.Location = new Point(25, 90);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(630, 180);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Burgers";
            // 
            // RdBtnSmash
            // 
            RdBtnSmash.AutoSize = true;
            RdBtnSmash.Location = new Point(6, 115);
            RdBtnSmash.Name = "RdBtnSmash";
            RdBtnSmash.Size = new Size(270, 35);
            RdBtnSmash.TabIndex = 5;
            RdBtnSmash.TabStop = true;
            RdBtnSmash.Text = "Smash Burger (250TL)";
            RdBtnSmash.UseVisualStyleBackColor = true;
            // 
            // RdBtnChicken
            // 
            RdBtnChicken.AutoSize = true;
            RdBtnChicken.Location = new Point(334, 115);
            RdBtnChicken.Name = "RdBtnChicken";
            RdBtnChicken.Size = new Size(285, 35);
            RdBtnChicken.TabIndex = 3;
            RdBtnChicken.TabStop = true;
            RdBtnChicken.Text = "Chicken Burger (200TL)";
            RdBtnChicken.UseVisualStyleBackColor = true;
            // 
            // RdBtnBeef
            // 
            RdBtnBeef.AutoSize = true;
            RdBtnBeef.Location = new Point(334, 49);
            RdBtnBeef.Name = "RdBtnBeef";
            RdBtnBeef.Size = new Size(248, 35);
            RdBtnBeef.TabIndex = 1;
            RdBtnBeef.TabStop = true;
            RdBtnBeef.Text = "Beef Burger (300TL)";
            RdBtnBeef.UseVisualStyleBackColor = true;
            // 
            // RdBtnSteak
            // 
            RdBtnSteak.AutoSize = true;
            RdBtnSteak.Location = new Point(6, 49);
            RdBtnSteak.Name = "RdBtnSteak";
            RdBtnSteak.Size = new Size(258, 35);
            RdBtnSteak.TabIndex = 0;
            RdBtnSteak.TabStop = true;
            RdBtnSteak.Text = "Steak Burger (350TL)";
            RdBtnSteak.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.Transparent;
            groupBox2.Controls.Add(ChkBxEgg);
            groupBox2.Controls.Add(ChkBxBacon);
            groupBox2.Controls.Add(ChkBxMushroom);
            groupBox2.Controls.Add(ChkBxCheese);
            groupBox2.Location = new Point(25, 304);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(513, 134);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "Extras";
            // 
            // ChkBxEgg
            // 
            ChkBxEgg.AutoSize = true;
            ChkBxEgg.Location = new Point(247, 93);
            ChkBxEgg.Name = "ChkBxEgg";
            ChkBxEgg.Size = new Size(149, 35);
            ChkBxEgg.TabIndex = 3;
            ChkBxEgg.Text = "Egg (20TL)";
            ChkBxEgg.UseVisualStyleBackColor = true;
            // 
            // ChkBxBacon
            // 
            ChkBxBacon.AutoSize = true;
            ChkBxBacon.Location = new Point(6, 87);
            ChkBxBacon.Name = "ChkBxBacon";
            ChkBxBacon.Size = new Size(229, 35);
            ChkBxBacon.TabIndex = 2;
            ChkBxBacon.Text = "Beef Bacon (50TL)";
            ChkBxBacon.UseVisualStyleBackColor = true;
            // 
            // ChkBxMushroom
            // 
            ChkBxMushroom.AutoSize = true;
            ChkBxMushroom.Location = new Point(247, 46);
            ChkBxMushroom.Name = "ChkBxMushroom";
            ChkBxMushroom.Size = new Size(227, 35);
            ChkBxMushroom.TabIndex = 1;
            ChkBxMushroom.Text = "Mushroom (30TL)";
            ChkBxMushroom.UseVisualStyleBackColor = true;
            // 
            // ChkBxCheese
            // 
            ChkBxCheese.AutoSize = true;
            ChkBxCheese.Location = new Point(5, 46);
            ChkBxCheese.Name = "ChkBxCheese";
            ChkBxCheese.Size = new Size(183, 35);
            ChkBxCheese.TabIndex = 0;
            ChkBxCheese.Text = "Cheese (30TL)";
            ChkBxCheese.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            groupBox3.BackColor = Color.Transparent;
            groupBox3.Controls.Add(ChkBxWater);
            groupBox3.Controls.Add(ChkBxCola);
            groupBox3.Controls.Add(ChkBxNugget);
            groupBox3.Controls.Add(ChkBxFries);
            groupBox3.Location = new Point(25, 480);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(513, 134);
            groupBox3.TabIndex = 4;
            groupBox3.TabStop = false;
            groupBox3.Text = "Sides";
            // 
            // ChkBxWater
            // 
            ChkBxWater.AutoSize = true;
            ChkBxWater.Location = new Point(247, 93);
            ChkBxWater.Name = "ChkBxWater";
            ChkBxWater.Size = new Size(173, 35);
            ChkBxWater.TabIndex = 7;
            ChkBxWater.Text = "Water (15TL)";
            ChkBxWater.UseVisualStyleBackColor = true;
            // 
            // ChkBxCola
            // 
            ChkBxCola.AutoSize = true;
            ChkBxCola.Location = new Point(6, 93);
            ChkBxCola.Name = "ChkBxCola";
            ChkBxCola.Size = new Size(156, 35);
            ChkBxCola.TabIndex = 6;
            ChkBxCola.Text = "Cola (40TL)";
            ChkBxCola.UseVisualStyleBackColor = true;
            // 
            // ChkBxNugget
            // 
            ChkBxNugget.AutoSize = true;
            ChkBxNugget.Location = new Point(247, 37);
            ChkBxNugget.Name = "ChkBxNugget";
            ChkBxNugget.Size = new Size(200, 35);
            ChkBxNugget.TabIndex = 5;
            ChkBxNugget.Text = "Nuggets (60TL)";
            ChkBxNugget.UseVisualStyleBackColor = true;
            // 
            // ChkBxFries
            // 
            ChkBxFries.AutoSize = true;
            ChkBxFries.Location = new Point(6, 37);
            ChkBxFries.Name = "ChkBxFries";
            ChkBxFries.Size = new Size(159, 35);
            ChkBxFries.TabIndex = 4;
            ChkBxFries.Text = "Fries (60TL)";
            ChkBxFries.UseVisualStyleBackColor = true;
            // 
            // btnOrderAdd
            // 
            btnOrderAdd.BackColor = Color.MistyRose;
            btnOrderAdd.Location = new Point(581, 350);
            btnOrderAdd.Name = "btnOrderAdd";
            btnOrderAdd.Size = new Size(141, 226);
            btnOrderAdd.TabIndex = 5;
            btnOrderAdd.Text = "Add Order";
            btnOrderAdd.UseVisualStyleBackColor = false;
            btnOrderAdd.Click += btnOrderAdd_Click;
            // 
            // lstBxOrders
            // 
            lstBxOrders.FormattingEnabled = true;
            lstBxOrders.HorizontalScrollbar = true;
            lstBxOrders.ItemHeight = 31;
            lstBxOrders.Location = new Point(685, 24);
            lstBxOrders.Name = "lstBxOrders";
            lstBxOrders.Size = new Size(482, 190);
            lstBxOrders.TabIndex = 6;
            // 
            // btnRecevied
            // 
            btnRecevied.BackColor = Color.IndianRed;
            btnRecevied.Location = new Point(801, 220);
            btnRecevied.Name = "btnRecevied";
            btnRecevied.Size = new Size(278, 119);
            btnRecevied.TabIndex = 7;
            btnRecevied.Text = "Order Recevied";
            btnRecevied.UseVisualStyleBackColor = false;
            btnRecevied.Click += this.btnRecevied_Click;
            // 
            // BurgerMenu
            // 
            AutoScaleDimensions = new SizeF(14F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.fast_food;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1193, 650);
            Controls.Add(btnRecevied);
            Controls.Add(lstBxOrders);
            Controls.Add(btnOrderAdd);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(txtBxName);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(5);
            Name = "BurgerMenu";
            Text = "Orders Menu";
            Load += BurgerMenu_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtBxName;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private RadioButton radioButton4;
        private RadioButton radioButton3;
        private RadioButton RdBtnBeef;
        private RadioButton RdBtnSteak;
        private GroupBox groupBox3;
        private RadioButton RdBtnChicken;
        private RadioButton RdBtnSmash;
        private CheckBox ChkBxCheese;
        private CheckBox ChkBxEgg;
        private CheckBox ChkBxBacon;
        private CheckBox ChkBxMushroom;
        private CheckBox ChkBxWater;
        private CheckBox ChkBxCola;
        private CheckBox ChkBxNugget;
        private CheckBox ChkBxFries;
        private Button btnOrderAdd;
        private ListBox lstBxOrders;
        private Button btnRecevied;
    }
}
