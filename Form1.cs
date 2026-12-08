namespace bt_buoi3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void them_Click(object sender, EventArgs e)
        {
          
            ListViewItem item = new ListViewItem(txtHo.Text);
            item.SubItems.Add(txtTen.Text);
            item.SubItems.Add(txtsdt.Text);
            listView1.Items.Add(item);

        }

        private void sua_Click(object sender, EventArgs e)
        {
            if(listView1.SelectedItems.Count > 0)
            {
                ListViewItem item = listView1.SelectedItems[0];
                item.SubItems[0].Text = txtHo.Text;
                item.SubItems[1].Text = txtTen.Text;
                item.SubItems[2].Text = txtsdt.Text;
            }
        }

        private void xoa_Click(object sender, EventArgs e)
        {
            //xoa các item được chọn trong ListView
            if(listView1.SelectedItems.Count > 0)
            {
                foreach (ListViewItem item in listView1.SelectedItems)
                {
                    listView1.Items.Remove(item);
                }
            }

        }
    }
}
