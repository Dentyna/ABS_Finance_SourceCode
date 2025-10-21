using AbsTools;
using AbsTools.UI;
using AbsTools.UI.DataWindows;
using AbsTools.AbsLib;
using AbsTools.CliNmSpace;
using AbsTools.SrvCliNmSpace;
using Sybase.DataWindow;

using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;


namespace fin_i_dctdeposit
{
    public partial class fin_i_dctdeposit : AbsTools.UI.ABSUserControlSearch
    {

        #region Varible
        private string PBLName = "17.FIN\\fin_i_dctdeposit\\fin_i_dctdeposit.pbl";
        Hashtable cacheForm;
        Hashtable _hstPrint = new Hashtable();
        #endregion
        public fin_i_dctdeposit()
        {
            InitializeComponent();
        }

        private void fin_i_iptrgtq_UE_Init(object sender, EventArgs e)
        {
                     
           
            this.US_SetTran();
         
         
        }

        private void US_SetTran()
        {
            RemoteTrans[] rmttran = new RemoteTrans[2];
            rmttran[0].PBLName = this.PBLName;
            rmttran[0].Name = "dw_main";

            rmttran[1].PBLName = this.PBLName;
            rmttran[1].Name = "dw_dctorderdeposit";

            RemoteDfRet[] rmtret = this.RemotingLib.SetTrans(rmttran);
            this.dw_1.SetFullState(rmtret[0].FullState);
            this.dw_2.SetFullState(rmtret[1].FullState);
            DateTime curdate = DateTime.Now.Date;

            this.dw_1.SetItemDate(1, "stdate", curdate);
            this.dw_1.SetItemDate(1, "enddate", curdate);
            this.dw_1.setDataDateTime("d_stdate","d_enddate");


            this.ToolbarSwitch = "10011111";
            this.dw_2.Reset();

            this.dw_1.preKeyDown = false;
            this.UseSearch = false;
            this.UseSearchOption = false;

        }

        private void US_Find()
        { 
            this.dw_1.AcceptText();
            this.dw_1.freshObj();   //อย่าลืมเอาออก

           

            string strWhere = " 1=1 ";

            //if (this.dw_1.IsItemNull(1, "stdate") ||this.dw_1.IsItemNull(1, "enddate") )
            //{
               
            //        MsgBox.Show("MNSTDD", 0, "กรุณาระบุวันที่รับบริการ");
               
            //    return;
            //}

//            strWhere += @" and (
//  (a.STATUS  IN (1)  AND    a.DCTREQNO IS NULL )
// or 
//  (a.STATUS  IN (1)  AND    a.DCTREQNO IS NOT NULL AND (select count(*) from DCTORDERPATHO B WHERE B.HN =a.HN AND B.DCTREQNO =a.DCTREQNO AND B.CNFMDATE IS NOT NULL ) > 0  )
//  or 
//  (a.STATUS  IN (1)  AND    a.DCTREQNO IS NOT NULL AND (select count(*) from OPDDCTPATHO B WHERE B.HN =a.HN AND B.DCTREQNO =a.DCTREQNO AND B.CNFMDATE IS NOT NULL ) > 0  )

//) ";

            strWhere += @" and  (case  
          when a.status <> 1 then 1
          when a.status = 1 
            and 
           ( 
                 (a.DCTREQNO IS NULL)
            or ( a.DCTREQNO IS NOT NULL AND (select count(*) from DCTORDERPATHO B WHERE B.HN =a.HN AND B.DCTREQNO =a.DCTREQNO AND B.CNFMDATE IS NOT NULL ) > 0 )
            or ( a.DCTREQNO IS NOT NULL AND (select count(*) from OPDDCTPATHO B WHERE B.HN =a.HN AND B.DCTREQNO =a.DCTREQNO AND B.CNFMDATE IS NOT NULL )  > 0)
            or (a.STATUS  IN (1)  AND    a.DCTREQNO IS  NOT NULL  AND  a.REQFROM  = 2 )
           ) then 1 else 0 end  
       ) = 1 ";


            if (!this.dw_1.IsItemNull(1, "an"))
            {
                strWhere += " and a.an = " + this.dw_1.GetItemDouble(1, "an");
            }
            else
            {

                if (!this.dw_1.IsItemNull(1, "ipt") && this.dw_1.GetItemDouble(1, "ipt") == 1)
                {
                    strWhere += " and a.an is null ";

                    //if (!this.dw_1.IsItemNull(1, "stdate"))
                    //    strWhere += " and a.vstdate >= " + this.ToFilterDateFormat(this.dw_1.GetItemDate(1, "stdate"));
                    //if (!this.dw_1.IsItemNull(1, "enddate"))
                    //    strWhere += " and a.vstdate <= " + this.ToFilterDateFormat(this.dw_1.GetItemDate(1, "enddate"));
                }
                else
                {
                    strWhere += " and a.an is not null ";

                    

                }


                if (!this.dw_1.IsItemNull(1, "stdate"))
                    strWhere += " and a.firstdate >= " + this.ToFilterDateFormat(this.dw_1.GetItemDate(1, "stdate"));
                if (!this.dw_1.IsItemNull(1, "enddate"))
                    strWhere += " and a.firstdate < " + this.ToFilterDateFormat(this.dw_1.GetItemDate(1, "enddate").AddDays(1));


                if (!this.dw_1.IsItemNull(1, "an"))
                    strWhere += " and a.an = " + this.dw_1.GetItemDouble(1, "an");
                if (!this.dw_1.IsItemNull(1, "hn"))
                    strWhere += " and a.hn = " + this.dw_1.GetItemDouble(1, "hn");

            }

           

            if (!this.dw_1.IsItemNull(1, "status") && this.dw_1.GetItemDouble(1, "status") != 9)
                strWhere += " and a.status = " + this.dw_1.GetItemDouble(1, "status");


          

            RemoteDw rmtdw = new RemoteDw();
            rmtdw.PBLName = this.PBLName;
            rmtdw.Name = "dw_dctorderdeposit";
            rmtdw.Expression = strWhere;

            RemoteDfRet rmtret = new RemoteDfRet();
            rmtret = this.RemotingLib.GetFullStateDw(rmtdw);

            this.dw_2.SetFullState(rmtret.FullState);

            this.dw_2.useFocusIndicator = true;
            this.dw_2.useHeaderSort = true;
            //this.dw_2.useCheckAll = true;

        }

        private void fin_i_iptrgtq_UE_New(object sender, EventArgs e)
        {
            this.US_SetTran();
          
        }

        private void fin_i_iptrgtq_UE_Find(object sender, EventArgs e)
        {
            this.dw_1.AcceptText();
            this.US_Find();
        }

      

      

     

        private void dw_1_ItemChanged(object sender, Sybase.DataWindow.ItemChangedEventArgs e)
        {
            switch(e.ColumnName) 
            {
                case "h_hn":
                    if (e.Data != null && e.Data.Trim() != "")
                    {
                        this.dw_1.SetItemNull(1, "ptname");
                        this.dw_1.SetItemNull(1, "an");
                        this.dw_1.SetItemNull(1, "h_an");
                        string ptname = UF_GetHN();
                        if (ptname != "")
                        {
                            this.dw_1.SetItemString(1, "ptname", ptname);
                        }
                        else
                        {
                            this.dw_1.SetItemNull(1, "ptname");
                        }
                        
                        e.Action = ItemChangedAction.Accept;
                    }
                    else
                    {
                        this.dw_1.SetItemNull(1, "an");
                        this.dw_1.SetItemNull(1, "h_an");
                        this.dw_1.SetItemNull(1, "hn");
                        this.dw_1.SetItemNull(1, "h_hn");
                        this.dw_1.SetItemNull(1, "ptname");
                        e.Action = ItemChangedAction.Accept;
                    }
                    break;

                case "h_an":
                    if (e.Data != null && e.Data.Trim() != "")
                    {
                        this.dw_1.SetItemNull(1, "ptname");
                        this.dw_1.SetItemNull(1, "hn");
                        this.dw_1.SetItemNull(1, "h_hn");

                        string ptname = UF_GetAN();
                        if (ptname != "")
                        {
                            this.dw_1.SetItemString(1, "ptname", ptname);
                        }
                        else
                        {
                            this.dw_1.SetItemNull(1, "ptname");
                        }

                        e.Action = ItemChangedAction.Accept;
                    }
                    else
                    {
                        this.dw_1.SetItemNull(1, "an");
                        this.dw_1.SetItemNull(1, "h_an");
                        this.dw_1.SetItemNull(1, "hn");
                        this.dw_1.SetItemNull(1, "h_hn");
                        this.dw_1.SetItemNull(1, "ptname");
                        e.Action = ItemChangedAction.Accept;
                    }
                    break;
                
            }
        }


        private string UF_GetAN()
        {
            string result = "";

            try { 

              string sql = "select pt.dspname ,pt.hn from pt,ipt where ipt.hn = pt.hn  and ipt.an = " + this.dw_1.GetItemDouble(1,"an");
                RemoteDfRet rmtret = this.RemotingLib.GetRunTimeDataWindow(sql,FlagNonQuery.Retrieve);
                if (rmtret.RowCount > 0)
                {
                    ADataStore ds = new ADataStore();
                    ds.SetFullState(rmtret.FullState);
                    result = ds.GetItemString(1, 1);
                    this.dw_1.SetItemDouble(1, "hn", ds.GetItemDouble(1, 2));
                    this.dw_1.setDataNo("h_hn");
                    ds.Dispose();
                }
                else
                {
                    MsgBox.Show("ไม่พบข้อมูลผู้ป่วย", "ePhis", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch { }

            return result;
        }
        private string UF_GetHN()
        {
            string result = "";

            try { 

              string sql = "select dspname from pt where hn = " + this.dw_1.GetItemDouble(1,"hn");
                RemoteDfRet rmtret = this.RemotingLib.GetRunTimeDataWindow(sql,FlagNonQuery.Retrieve);
                if(rmtret.RowCount > 0)
                {
                    ADataStore ds = new ADataStore();
                    ds.SetFullState(rmtret.FullState);
                    result = ds.GetItemString(1,1);
                    ds.Dispose();
                }
                else
                {
                    MsgBox.Show("ไม่พบข้อมูลผู้ป่วย", "ePhis", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch { }

            return result;
        }


        private void um_report(int flgPrint)
        {
            if (this._hstPrint.Contains("printernm") == false)
                this._hstPrint = AbsTools.AbsLib.CliLib.GetPrinter2(this.RemotingLib, this.SysInfo.ComputerName, "DCTDEPOSIT-RPT01");

            if (this._hstPrint.Contains("printernm") == false)
            {

                MsgBox.Show("MNSTDD", 0, "ไม่ได้ตั้งค่าเครื่องพิมพ์ [DCTDEPOSIT-RPT01]");

                return;
            }



            

                string exp = "";

                
                for (int ii = 1; ii <= this.dw_2.RowCount; ii++)
                {

                    if (exp == "")
                        exp = "(a.depositordno = " + this.dw_2.GetItemDouble(ii, "depositordno") + " and a.depositcode = '" + this.dw_2.GetItemString(ii, "depositcode") + "') \r\n";
                    else
                        exp += " or (a.depositordno = " + this.dw_2.GetItemDouble(ii, "depositordno") + " and a.depositcode = '" + this.dw_2.GetItemString(ii, "depositcode") + "') \r\n";

                }

                if (exp == "")
                {
                    exp = "1=2";
                }
                else
                {
                    exp = "(" + exp + ")";
                }
               

                RemoteDw rmtdw = new RemoteDw();
                rmtdw.PBLName = this.PBLName;
                rmtdw.Name = "dw_rpt";
                rmtdw.Expression = exp;

               




                RemoteDfRet rmtret = new RemoteDfRet();
                rmtret = this.RemotingLib.GetFullStateDw(rmtdw);
                ADataStore ds = new ADataStore();
                ds.SetFullState(rmtret.FullState);


                if (ds.RowCount > 0)
                {


                    if (this._hstPrint.Contains("printernm"))
                    {
                        ds.Modify("DataWindow.Printer='" + this._hstPrint["printernm"].ToString() + "'");
                    }

                    try
                    {
                        if (flgPrint == 2)
                        {
                            ds.Print();
                        }
                        else
                        {
                            base.AMDIParent.OpenReport(ds.GetFullState());
                        }
                        return;
                    }
                    catch (Exception exception2)
                    {
                        base.MsgBox.Show(exception2.Message);
                        return;
                    }
                }
                else
                {
                    MsgBox.Show("MNSTDD", 0, "ไม่พบข้อมูล");
                }
            
        }
      
        private void fin_i_iptrgtq_UE_Print(object sender, EventArgs e)
        {
            this.um_report(2);
        }

       
        private void dw_1_KeyDown(object sender, KeyEventArgs e)
        {
           
            string col = this.dw_1.GetColumnName();
            switch (col)
            {
                case "h_hn":
                    if (this.dw_1.IsItemNull(1, "h_hn"))
                    {
                        this.dw_1.SetItemNull(1, "an");
                        this.dw_1.SetItemNull(1, "h_an");
                        this.dw_1.SetItemNull(1, "hn");
                        this.dw_1.SetItemNull(1, "h_hn");
                        this.dw_1.SetItemNull(1, "ptname");
                      
                    }
                    break;

                case "h_an":
                    if (this.dw_1.IsItemNull(1, "h_an"))
                    {
                        this.dw_1.SetItemNull(1, "an");
                        this.dw_1.SetItemNull(1, "h_an");
                        this.dw_1.SetItemNull(1, "hn");
                        this.dw_1.SetItemNull(1, "h_hn");
                        this.dw_1.SetItemNull(1, "ptname");
                       
                    }
                    break;

            }

            this.dw_1.AcceptText();
        }

        private void dw_2_ButtonClicked(object sender, ButtonClickedEventArgs e)
        {
            string obj = this.dw_2.ObjectUnderMouse.Gob.Name;
            int row =  this.dw_2.ObjectUnderMouse.RowNumber;

            string tmp_exc = "-99";

            if (obj == "b_de")
            {
                if (MsgBox.Show("ต้องการยกเว้นเงินรับฝากใช่หรือไม่ ?", "ePhis", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    if(!this.dw_2.IsItemNull(row,"exceptdeposit"))
                        tmp_exc = this.dw_2.GetItemDouble(row,"exceptdeposit").ToString();

                    this.dw_2.SetItemDouble(row, "exceptdeposit", 1);
                    
                    RemoteSave rmtsave = new RemoteSave();
                    rmtsave.PBLName = this.PBLName;
                    rmtsave.Name = "dw_dctorderdeposit";
                    rmtsave.Changes = this.dw_2.GetChanges();

                    ReturnMsg rtn = this.RemotingLib.SetDataWindowChange(rmtsave);
                    if (rtn.MsgStatus == EMsgStatus.OK)
                    {
                        MsgBox.Show("MNSTDD", 1);
                        this.dw_2.Filter();
                    }
                    else
                    {
                        if (tmp_exc == "-99")
                            this.dw_2.SetItemNull(row, "exceptdeposit");
                        else
                            this.dw_2.SetItemDouble(row, "exceptdeposit", Convert.ToDouble(tmp_exc));
                    }

                    this.dw_2.ResetUpdateStatus();
                }
            }
        }

        private void dw_2_DoubleClick(object sender, EventArgs e)
        {
            int row = this.dw_2.ObjectUnderMouse.RowNumber;
            if (row > 0)
            {
                this.Call_INCDEPOSIT(row);
            }

        }

        private void Call_INCDEPOSIT(int row)
        {
            ABSUserControl UC2Open = null;
            string classname = "fin_i_incdeposit.incdeposit";
            string location = "";
            string assambly = "fin_i_incdeposit.dll";
            string name = "";

            string sql = "select location,name from phisapp where classname = '" + classname + "'";
            RemoteDfRet rmtret = new RemoteDfRet();
            rmtret = this.RemotingLib.GetRunTimeDataWindow(sql, FlagNonQuery.Retrieve);
            ADataStore ds = new ADataStore();
            ds.SetFullState(rmtret.FullState);
            if (ds.RowCount > 0 && !ds.IsItemNull(1, 1))
            {
                location = ds.GetItemString(1, 1);
                name = ds.GetItemString(1, 2);
            }

            // location = "";

            string FormParam = "";

            if (this.cacheForm == null) this.cacheForm = new Hashtable();

            if (this.cacheForm.Contains(classname))
            {
                UC2Open = ((AbsTools.UI.ABSUserControl)this.cacheForm[classname]);
            }
            else
            {
                UC2Open = ((AbsTools.UI.ABSUserControl)this.AMDIParent.CreateInstance(location, assambly, classname));
                if (UC2Open == null) return;
                this.cacheForm.Add(classname, UC2Open);
            }

            if (UC2Open == null) return;

            FormParam += "MODULE=FIN_I_DCTDEPOSIT, CALLFORM=FIN_I_DCTDEPOSIT, SUBFORM=1";

            FormParam += ",HN=" + this.dw_2.GetItemDouble(row, "hn");

            if(!this.dw_2.IsItemNull(row,"an"))
                FormParam += ",AN=" + this.dw_2.GetItemDouble(row, "an");

            /*
            _CurAn = this.dw_2.GetItemDouble(row, "an");

            if (!this.dw_2.IsItemNull(row, "incpt_pttypeext"))
            {
                FormParam += ",PTTYPEEXT=" + this.dw_2.GetItemString(row, "incpt_pttypeext");
            }
            if (!this.dw_2.IsItemNull(row, "incpt_pttype"))
            {
                FormParam += ",PTTYPE=" + this.dw_2.GetItemString(row, "incpt_pttype");
            }

            if (!this.dw_2.IsItemNull(row, "ipt_claimlct"))
            {
                FormParam += ",CLAIMLCT=" + this.dw_2.GetItemDouble(row, "ipt_claimlct");
            }
            if (!this.dw_2.IsItemNull(row, "iptclaimlct_dspname"))
            {
                FormParam += ",CLAIMLCT_DSPNAME=" + this.dw_2.GetItemString(row, "iptclaimlct_dspname");
            }

            if (!this.dw_2.IsItemNull(row, "chk_csprvlg_opd") && this.dw_2.GetItemDouble(row, "chk_csprvlg_opd") > 0)
            {
                FormParam += ",CSPRVLG_OPD=" + this.dw_2.GetItemDouble(row, "chk_csprvlg_opd");
            }
             * */

            this.PtInfo = new PtInfo();
            PtInfo.IntHN = Convert.ToInt32(this.dw_2.GetItemDouble(row, "hn"));

            if (!this.dw_2.IsItemNull(row, "an"))
            {
                this.PtInfo.IPtInfo = new IPtInfo();
                this.PtInfo.IPtInfo.IntAN = Convert.ToInt32(this.dw_2.GetItemDouble(row, "an"));
            }

            UC2Open.SysInfo = this.SysInfo;
            UC2Open.PtInfo = this.PtInfo;
            UC2Open.Permission = "010";
            UC2Open.FormParam = FormParam;
            UC2Open.HptProp = this.HptProp;
            UC2Open.Dock = DockStyle.Fill;
            UC2Open.Title = "[" + name + "]";//this.Title;
            UC2Open.RemotingLib = this.RemotingLib;
            UC2Open.Name = classname;
            UC2Open.UE_Exit -= new System.EventHandler(this.AMDIParent.SubForm_Exit);
            UC2Open.UE_Exit -= new EventHandler(UC2Open_UE_Exit);
            UC2Open.UE_Exit += new System.EventHandler(this.AMDIParent.SubForm_Exit);
            UC2Open.UE_Exit += new EventHandler(UC2Open_UE_Exit);
            //UC2Open.AMDIParent = this.AMDIParent;
            AbsTools.UI.TabStrips.ATabStripItem parentTab;
            parentTab = ((AbsTools.UI.TabStrips.ATabStripItem)this.Parent);
            parentTab.Title = name;
            parentTab.ToolTipText = parentTab.Title;
            parentTab.Controls.Add(UC2Open);
            UC2Open.BringToFront();
            UC2Open.OnUE_Init(null, new EventArgs());




        }



        private void UC2Open_UE_Exit(object sender, EventArgs e)
        {
            this.US_Find();
            //if (_CurAn > 0 && this.dw_2.RowCount > 0)
            //{
            //    //int frow = this.dw_2.FindRow("an = " + _CurAn, 1, this.dw_2.RowCount);
            //    //if (frow > 0)
            //    //{
            //    //    this.dw_2.SetRow(frow);
            //    //    this.dw_2.ScrollToRow(frow);
            //    //}
            //}
        }

        private void fin_i_dctdeposit_UE_Preview(object sender, EventArgs e)
        {
            this.um_report(1);
        }

       
    }
}
