namespace WinFormsApp4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int day;
            day = int.Parse(tbDay.Text);
            //switch (day)
            //{
            //    case 1:
            //        lblDay.Text = "Monday";
            //        break;
            //    case 2:
            //        lblDay.Text = "Tuesday";
            //        break;
            //    case 3:
            //        lblDay.Text = "Wednesday";
            //        break;
            //    case 4:
            //        lblDay.Text = "Thursday";
            //        break;
            //    case 5:
            //        lblDay.Text = "Friday";
            //        break;
            //    case 6:
            //        lblDay.Text = "Saturday";
            //        break;
            //    case 7:
            //        lblDay.Text = "Sunday";
            //        break;
            //    default:
            //        lblDay.Text = "Invalid number";
            //        break;
            //}

            if (day > 0)
            {
                if (day < 8)
                {
                    switch (day)
                    {
                        case 1:
                            lblDay.Text = "Monday";
                            break;
                        case 2:
                            lblDay.Text = "Tuesday";
                            break;
                        case 3:
                            lblDay.Text = "Wednesday";
                            break;
                        case 4:
                            lblDay.Text = "Thursday";
                            break;
                        case 5:
                            lblDay.Text = "Friday";
                            break;
                        case 6:
                            lblDay.Text = "Saturday";
                            break;
                        case 7:
                            lblDay.Text = "Sunday";
                            break;
                    }
                }
                else
                {
                    lblDay.Text = "Invalid number";
                }
            }
            else
            {
                lblDay.Text = "Invalid number";
            }
        }

        private void btnDo_Click(object sender, EventArgs e)
        {
            listDo.Items.Clear();
            int num = int.Parse(tbNumber.Text);
            int i = 0;
            do
            {
                listDo.Items.Add($"{i} * {num} = {i * num}");
                i++;
            } while (i <= 10);
        }

        private void listDo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnFor_Click(object sender, EventArgs e)
        {
            listFor.Items.Clear();
            int num = int.Parse(tbNumber.Text);
            for (int i = 0; i <= 10; i++)
            {
                listFor.Items.Add($"{i} * {num} = {i * num}");
            }
        }

        private void btnWhile_Click(object sender, EventArgs e)
        {
            listWhile.Items.Clear();
            int num = int.Parse(tbNumber.Text);
            int i = 0;
            while (i <= 10)
            {
                listWhile.Items.Add($"{i} * {num} = {i * num}");
                i++;
            }
        }
    }
}
