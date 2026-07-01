using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

namespace diseasePrediction.Admin
{
    public partial class CreateStaffs : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.IsPostBack)
            {
                txtUserId.Focus();

                if (Request.QueryString["staffId"] == null)
                {

                }
                else
                {
                    loadStaff();
                }
            }

        }

        //function to load staff details
        private void loadStaff()
        {
            BLL obj = new BLL();
            DataTable tab = new DataTable();
            tab = obj.GetUserById(Request.QueryString["staffId"]);

            Session["staffId"] = null;
            Session["staffId"] = Request.QueryString["staffId"];

            if (tab.Rows.Count > 0)
            {
                txtUserId.Text = tab.Rows[0]["UserId"].ToString();
                txtPassword.Text = tab.Rows[0]["Password"].ToString();
               
                txtEmailId.Text = tab.Rows[0]["EmailId"].ToString();

                string dataTextField = DropDownListType.Items.FindByValue(tab.Rows[0]["UserType"].ToString()).ToString();

                ListItem item = new ListItem(dataTextField, dataTextField);
                int index = DropDownListType.Items.IndexOf(item);

                if (index != -1)

                    DropDownListType.SelectedIndex = index;       
            }



            btnSubmit.Text = "Update";
        }


        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            BLL obj = new BLL();

            if (btnSubmit.Text.Equals("Submit"))
            {
                try
                {
                    if (obj.CheckUserId(txtUserId.Text))
                    {
                        obj.InsertUser(txtUserId.Text, txtPassword.Text, DropDownListType.SelectedValue, txtEmailId.Text);

                        //Emails.MailSender.SendEmail(" ", " ", txtEmailId.Value, "Credentials", "User Id=" + txtUserId.Value + "and Pwd=" + txtPassword.Value, " ");

                        ClientScript.RegisterStartupScript(this.GetType(), "Key", "<Script>alert('New Staff Added Successfully')</script>");
                        txtEmailId.Text = string.Empty;
                        txtPassword.Text = string.Empty;
                        txtUserId.Text = string.Empty;                       

                    }
                    else
                    {
                        ClientScript.RegisterStartupScript(this.GetType(), "Key", "<Script>alert('UserId Exists!!!')</script>");
                    }
                }
                catch
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "Key", "<Script>alert('Server Error!')</script>");
                }
            }
            else if (btnSubmit.Text.Equals("Update"))
            {
                if (txtUserId.Text.Equals(Session["staffId"].ToString()))
                {
                    try
                    {
                        obj.UpdateUser(txtUserId.Text, txtPassword.Text, DropDownListType.SelectedValue, txtEmailId.Text, Session["staffId"].ToString());

                        //Emails.MailSender.SendEmail(" ", " ", txtEmailId.Value, "Credentials", "User Id=" + txtUserId.Value + "and Pwd=" + txtPassword.Value, " ");

                        ClientScript.RegisterStartupScript(this.GetType(), "Key", "<Script>alert('User Updated Successfully')</script>");
                        txtEmailId.Text = string.Empty;
                        txtPassword.Text = string.Empty;
                        txtUserId.Text = string.Empty;                       

                        btnSubmit.Text = "Submit";

                    }
                    catch
                    {
                        ClientScript.RegisterStartupScript(this.GetType(), "Key", "<Script>alert('Server Error!')</script>");
                    }
                }
                else
                {
                    if (obj.CheckUserId(txtUserId.Text))
                    {
                        try
                        {
                            obj.UpdateUser(txtUserId.Text, txtPassword.Text, DropDownListType.SelectedValue, txtEmailId.Text, Session["staffId"].ToString());

                            //Emails.MailSender.SendEmail(" ", " ", txtEmailId.Value, "Credentials", "User Id=" + txtUserId.Value + "and Pwd=" + txtPassword.Value, " ");

                            ClientScript.RegisterStartupScript(this.GetType(), "Key", "<Script>alert('User Updated Successfully')</script>");
                            txtEmailId.Text = string.Empty;
                            txtPassword.Text = string.Empty;
                            txtUserId.Text = string.Empty;                           

                            btnSubmit.Text = "Submit";

                        }
                        catch
                        {
                            ClientScript.RegisterStartupScript(this.GetType(), "Key", "<Script>alert('Server Error!')</script>");
                        }
                    }
                    else
                    {
                        ClientScript.RegisterStartupScript(this.GetType(), "Key", "<Script>alert('UserId Exists')</script>");
                    }
                }
            }
        }

    }
}