namespace FastBurgerMenu
{
    public partial class BurgerMenu : Form
    {
        public BurgerMenu()
        {
            InitializeComponent();
        }
        private void BurgerMenu_Load(object sender, EventArgs e)
        {
            txtBxName.Focus();
        }

        private void btnOrderAdd_Click(object sender, EventArgs e)
        {
            string Name=txtBxName.Text;
            string burger = "", extra = "", side = "";
            int toplam = 0;

            // Burgers
            if (RdBtnSteak.Checked)
            {
                burger = "Steack Burger";
                toplam = 350;
            }
            else if (RdBtnBeef.Checked)
            {
                burger = "Beef Burger";
                toplam = 300;
            }

            else if (RdBtnSmash.Checked)
            {
                burger = "Smash Burger";
                toplam = 250;
            }

            else if(RdBtnChicken.Checked)
            {
                burger = "Chicken Burger";
                toplam = 200;
            }

            // Extras
            if(ChkBxCheese.Checked)
            {
                extra += "Cheese, ";
                toplam += 30;
            }

            if (ChkBxMushroom.Checked)
            {
                extra += "Mushroom, ";
                toplam += 30;
            }

            if (ChkBxBacon.Checked)
            {
                extra += "Beef Bacon, ";
                toplam += 50;
            }

            if (ChkBxEgg.Checked)
            {
                extra += "Egg";
                toplam += 20;
            }

            //Sides
            if (ChkBxFries.Checked)
            {
                side += "Fries, ";
                toplam += 60;
            }

            if (ChkBxNugget.Checked)
            {
                side += "Nuggets, ";
                toplam += 60;
            }

            if (ChkBxCola.Checked)
            {
                side += "Cola, ";
                toplam += 40;
            }

            if (ChkBxWater.Checked)
            {
                side += "Water";
                toplam += 15;
            }


            string Order = $"{Name} | {burger} | Extras: {extra} | Sides: {side} | Total = {toplam}TL.";

            lstBxOrders.Items.Add(Order);
        }


        private void btnRecevied_Click(object sender, EventArgs e)
        {
            lstBxOrders.Items.Remove(lstBxOrders.SelectedItem);
        }
    }
}
