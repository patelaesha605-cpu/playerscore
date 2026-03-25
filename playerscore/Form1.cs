using Oracle.ManagedDataAccess.Client;
using System.Data;
using System.Drawing;

namespace playerscore
{
    public partial class Form1 : Form
    {
        string cos = "User ID=System;Password=it4;Data Source=localhost:1521;";
        OracleConnection oc;
        OracleDataAdapter da;
        OracleCommand cmd;
        OracleDataReader dr;
        public Form1()
        {
            InitializeComponent();
        }
        bool validateForm()
        {
            if (cmbteamname.SelectedIndex == -1)
            {
                MessageBox.Show("Select Team Name");
                cmbteamname.Focus();
                return false;
            }

            if (cmbplayername.SelectedIndex == -1)
            {
                MessageBox.Show("Select Player Name");
                cmbplayername.Focus();
                return false;
            }

            if (cmbmatchid.SelectedIndex == -1)
            {
                MessageBox.Show("Select Match ID");
                cmbmatchid.Focus();
                return false;
            }

            if (txtruns.Text == "")
            {
                MessageBox.Show("Enter Runs");
                txtruns.Focus();
                return false;
            }

            if (!int.TryParse(txtruns.Text, out int r))
            {
                MessageBox.Show("Runs must be numeric");
                txtruns.Focus();
                return false;
            }

            if (numericUpDown1.Value < 0)
            {
                MessageBox.Show("Wickets cannot be negative");
                numericUpDown1.Focus();
                return false;
            }

            return true;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (!validateForm())
                return;

            oc = new OracleConnection(cos);
            oc.Open();
            string query = $@"insert into playerscore values(
                {cmbteamname.SelectedValue},
                {cmbplayername.SelectedValue},
                {cmbmatchid.SelectedValue},
                {txtruns.Text},
                {numericUpDown1.Value})";
            cmd = new OracleCommand(query, oc);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Data Inserted");
            display();
            oc.Close();

        }
        void display()
        {
            oc = new OracleConnection(cos);
            oc.Open();
            string query = $@"select t.teamid, p.playerid, m.matchid, ps.runs, ps.wickets " +
                        "from playerscore ps, team t, player p, match m  "+
                        "where t.teamid=ps.teamid and m.matchid=ps.matchid and p.playerid=ps.playerid";
            da = new OracleDataAdapter(query, oc);
            DataTable dt=new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            oc.Close();
        }
        void loadteam()
        {
            oc = new OracleConnection(cos);
            oc.Open();
            string query = "select * from team";
            da = new OracleDataAdapter(query, oc);
            DataTable dt = new DataTable();
            da.Fill(dt);
            cmbteamname.DisplayMember = "teamname";
            cmbteamname.ValueMember = "teamid";
            cmbteamname.DataSource = dt;
            oc.Close();
        }
        void loadplayer()
        {
            oc = new OracleConnection(cos);
            oc.Open();
            string query = "select * from player";
            da = new OracleDataAdapter(query, oc);
            DataTable dt2 = new DataTable();
            da.Fill(dt2);
            cmbplayername.DisplayMember = "playername";
            cmbplayername.ValueMember = "playerid";
            cmbplayername.DataSource = dt2;
            oc.Close();
        }
        void loadmatch()
        {
            oc = new OracleConnection(cos);
            oc.Open();
            string query = "select * from match";
            da = new OracleDataAdapter(query, oc);
            DataTable dt3 = new DataTable();
            da.Fill(dt3);
            cmbmatchid.DisplayMember = "matchid";
            cmbmatchid.ValueMember = "matchid";
            cmbmatchid.DataSource = dt3;
            oc.Close();
        }
        private void cmbplayername_SelectedIndexChanged(object sender, EventArgs e)
        {
            oc = new OracleConnection(cos);
            oc.Open();
            cmd = new OracleCommand($@"select * from player where playername='{cmbplayername.Text}'", oc);
            dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                listBox1.Items.Clear();
                var id = Convert.ToInt32(dr["playerid"]);
                var pname = dr["playername"].ToString();
                var c = dr["country"].ToString();
                var type = dr["ptype"].ToString();
                var pr = dr["price"].ToString();
                listBox1.Items.Add(id);
                listBox1.Items.Add(pname);
                listBox1.Items.Add(c);
                listBox1.Items.Add(type);
                listBox1.Items.Add(pr);
            }
            oc.Close();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            oc = new OracleConnection(cos);
            oc.Open();
            display();
            loadteam();
            loadmatch();
            loadplayer();
            oc.Close();
        }

        private void cmbteamname_SelectedIndexChanged(object sender, EventArgs e)
        {
            oc=new OracleConnection(cos);
            oc.Open();
            cmd = new OracleCommand($@"select * from team where teamname='{cmbteamname.Text}'", oc);
            dr = cmd.ExecuteReader();
            if(dr.Read())
            {
                treeView1.Nodes.Clear();
                var tid = Convert.ToInt32(dr["teamid"]);
                var tname = dr["teamname"].ToString();
                var coach = dr["teamcoach"].ToString();
                var yoest = Convert.ToInt32(dr["yearsofest"]);
                treeView1.Nodes.Add(tid.ToString());
                treeView1.Nodes.Add(tname);
                treeView1.Nodes.Add(coach);
                treeView1.Nodes.Add(yoest.ToString());
            }
            oc.Close();
        }
    }
}
