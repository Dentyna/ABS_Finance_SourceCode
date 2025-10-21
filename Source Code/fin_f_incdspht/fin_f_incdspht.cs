using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Sybase.DataWindow;
using AbsTools.SrvCliNmSpace;
using AbsTools.AbsLib;
using AbsTools.UI;
using System.Threading;
using AbsTools.UI.DataWindows;
using System.Collections;

namespace fin_f_incdspht
{
    public partial class incdspht: AbsTools.UI.ABSUserControl
    {
        public incdspht()
        {
            InitializeComponent();
        }
        private Thread InitThread;
        private string PBLName = "17.FIN\\fin_f_incdpspth\\fin_f_incdpspth.pbl"; 
        DateTime dGetCurdate = AbsTools.AbsLib.SrvCliLib.GetCurDate();
        int dCurTime = AbsTools.AbsLib.SrvCliLib.ToIntTime(AbsTools.AbsLib.SrvCliLib.ToExtD(SrvCliLib.GetCurDate(), "%0H:%0M:%0s"));
        ADataStore DS_rcptlct = new ADataStore();
        ADataStore DS_lct = new ADataStore();
        ADataStore DS_dw_rcptlct_main = new ADataStore();
        ADataStore DS_frcfflsend = new ADataStore();
        ADataStore DS_frcflbill = new ADataStore();
        ADataStore ds_tmp_frrcptcut = new ADataStore();
       
        //private int old_click; 
        private int stu = 0;
        public decimal rcptlct = 0;
        public decimal icsndlct = 0;
        Hashtable _HstPrinterOthDtl;
        Hashtable _HstPrinterRCPT;

        //bool rowfocus = false;
        private void QueryInit()
        {
            BeginInvoke(new System.Windows.Forms.MethodInvoker(InitFrom));
        }
        private void InitFrom()
        {

            uf_setTran();
        }
       
        private void fin_f_incdspht_UE_Init(object sender, EventArgs e)
        {
            InitThread = new System.Threading.Thread(new System.Threading.ThreadStart(QueryInit));
            InitThread.IsBackground = true;
            InitThread.Name = "InitThread";
            InitThread.Start();
            


            //if (this.Permission != null && this.Permission != "")
            //{
            //    permisTool = this.Permission;
            //}
            //this.ToolbarSwitch = "11211221";
            //ChkLct();
            ///// +++++++++++++++++++++++++++++++++++++++ Start Thredding
            //UpdateThread = new System.Threading.Thread(new System.Threading.ThreadStart(QueryDataBase));
            //UpdateThread.IsBackground = true;
            //UpdateThread.Name = "UpdateThread";
            //UpdateThread.Start();
            ///// +++++++++++++++++++++++++++++++++++++++ End Thredding
        }


        private void ChkLct()
        {
            RemoteDw[] rmtTran = new RemoteDw[1];
            RemoteDfRet[] rmtRet = new RemoteDfRet[1];
            ADataStore hostid = new ADataStore();

            rmtTran[0].Name = "dw_hostid";
            rmtTran[0].PBLName = PBLName;
            rmtTran[0].Expression = "hostid.hostid = '" + this.AMDIParent.envMachine.MacAddress + "' and hostid.lct = " + this.SysInfo.Lct;

            try
            {
                rmtRet = this.RemotingLib.GetFullStateDws(rmtTran);
                if (rmtRet[0].FullState != null)
                {
                    hostid.SetFullState(rmtRet[0].FullState);
                    if (hostid.CurrentRow == 0)
                    {
                        MsgBox.Show("RCPT", 0,"ไม่ใช่หน่วยสรุป  กรุณาระบุหน่วยการเงิน");
                        this.OnUE_Exit(this, new EventArgs());
                        return;
                    }

                    rcptlct = hostid.GetItemDecimal(1, "lct");

                    ADataStore DsMax = new ADataStore();
                    RemoteDfRet rmtRtn = new RemoteDfRet();

                    string Syntax = "  SELECT  rcptlctconf.icsndlct as icsndlct  ,rcptlctconf.rcptlct as ctrlrcpt "
                    + " FROM rcptlctconf"
                    + " where      lctunitflag  = 1 and  rcptlctconf.rcptlct = " + hostid.GetItemDouble(1, "lct")
                    ;

                    try
                    {
                        rmtRtn = this.RemotingLib.GetRunTimeDataWindow(Syntax, FlagNonQuery.Retrieve);
                        DsMax.SetFullState(rmtRtn.FullState);
                        if (DsMax.RowCount == 0)
                        {
                            //if (!DsMax.IsItemNull(1, "ctrlrcpt"))
                            //{
                            //    if (DsMax.GetItemDouble(1, "ctrlrcpt") != 1)
                            //    {
                            //        MsgBox.Show("RCPT", 5);
                            //        this.OnUE_Exit(this, new EventArgs());
                            //        return;
                            //    }
                            //}
                            //else
                            //{
                            MsgBox.Show("RCPT", 0, "ไม่ใช่หน่วยสรุปการเงินกลาง");
                            this.OnUE_Exit(this, new EventArgs());
                            return;
                            //}
                        }
                        else
                        {
                            rcptlct = DsMax.GetItemDecimal(1, "ctrlrcpt");
                            icsndlct = DsMax.GetItemDecimal(1, "icsndlct");
                        }
                    }
                    catch (Exception ex)
                    {
                        MsgBox.Show(ex.Message);
                    }
                  
                }
            }
            catch (Exception ex)
            {
                MsgBox.Show(ex.Message);
            }
        }

        private void uf_setTran() 
        {
          
            
            {
                DS_frcfflsend = new ADataStore();
                DS_frcflbill = new ADataStore();
                RemoteDw[] rmtDwr = new RemoteDw[1];
                RemoteTrans[] rmtDwt = new RemoteTrans[1];
                RemoteDfRet[] rmtRefr = new RemoteDfRet[1];
                RemoteDfRet[] rmtReft = new RemoteDfRet[1];

                rmtDwt[0].Name = "dw_icrp_con";
                rmtDwt[0].PBLName = PBLName;

                rmtDwr[0].Name = "dw_f_incdspht";
                rmtDwr[0].PBLName = PBLName;
                rmtDwr[0].Expression = " incpt.incdate   >= " + AbsTools.AbsLib.CliLib.ToFilterDateFormat(AbsTools.AbsLib.SrvCliLib.GetCurDate().AddDays(-5).Date) + " and incpt.incdate   <= " + AbsTools.AbsLib.CliLib.ToFilterDateFormat(AbsTools.AbsLib.SrvCliLib.GetCurDate().Date);
     

                try
                {
                    rmtRefr = this.RemotingLib.GetFullStateDws(rmtDwr);
                    rmtReft = this.RemotingLib.SetTrans(rmtDwt);
                    //rmtRef1 = RemotingLib.GetFullStateDws(rmtDw);
                }
                catch (Exception ex)
                {
                    MsgBox.Show(ex.Message);
                }

                if (!AbsTools.AbsLib.CliLib.rmtMsgErr(rmtRefr)) { return; }


                if (rmtReft[0].RowCount > 0)
                {
                    this.dw_frcmain.SetFullState(rmtReft[0].FullState);
                }

                if (rmtRefr[0].FullState != null)
                {
                    this.dw_frcsend.SetFullState(rmtRefr[0].FullState);
                }
               


            }


           

            //dw_frcmain.SetItemDouble(1, "sendstf", SysInfo.Staff); 
            //dw_frcmain.SetItemString(1, "nmfirstfstf", SysInfo.DspName);
            //dw_frcmain.SetItemString(1, "sendstfnm", SysInfo.DspName);

           
            
           
            dw_frcmain.SetRowStatus(1, DataBuffer.Primary, RowStatus.NotModified);
            dw_frcmain.SetItemDateTime(1, "startdate", AbsTools.AbsLib.SrvCliLib.GetCurDate().AddDays(-5).Date);
            dw_frcmain.SetItemDateTime(1, "enddate", AbsTools.AbsLib.SrvCliLib.GetCurDate().Date);
             dw_frcmain.setDataDateTime( "d_enddate", "d_startdate");
            
          
        }

        private void uf_SetRetiev(string ObjNm, string ls_where, ADataWindow Dw)
        {
            RemoteDw rmtDw = new RemoteDw();
            RemoteDfRet rmtRef = new RemoteDfRet();

            rmtDw.Name = ObjNm;
            rmtDw.PBLName = PBLName;
            rmtDw.Expression = ls_where;
            try
            {
                rmtRef = this.RemotingLib.GetFullStateDw(rmtDw);
            }
            catch (Exception ex)
            {
                MsgBox.Show(ex.Message);
            }
            Dw.SetRedrawOff();
            Dw.SetFullState(rmtRef.FullState);
            Dw.SetRedrawOn();
        }

        private void uf_DsRetiev(string ObjNm, string ls_where, ADataStore Ds)
        {
            RemoteDw rmtDw = new RemoteDw();
            RemoteDfRet rmtRef = new RemoteDfRet();

            rmtDw.Name = ObjNm;
            rmtDw.PBLName = PBLName;
            rmtDw.Expression = ls_where;
            try
            {
                rmtRef = this.RemotingLib.GetFullStateDw(rmtDw);
            }
            catch (Exception ex)
            {
                MsgBox.Show(ex.Message);
            }
            Ds.SetFullState(rmtRef.FullState);

        }

        private void UM_SetPrinterRCPT()
        {
            this._HstPrinterRCPT = new Hashtable();
            this._HstPrinterRCPT = AbsTools.AbsLib.CliLib.GetPrinter(this.RemotingLib, this.SysInfo.MacAddress, "FIN_I_FRCETFL01");
            //this._HstPrinterRCPT = AbsTools.AbsLib.CliLib.GetPrinter(this.RemotingLib, this.AMDIParent.envMachine.MacAddress.ToString() + "-ICRCPT-RCPT");

            //this.UM_SetDisplayPrinter(this._HstPrinterRCPT, this.lnkRCPT);
        }


        private void fin_f_incdspht_UE_New(object sender, EventArgs e)
        {
            uf_setTran();
        }

        private void rcptlct_UE_Exit(object sender, EventArgs e)
        {
            this.Complete = true;
        }
              

        private void fin_f_incdspht_UE_About(object sender, EventArgs e)
        {
            CallAbout();
        }

        private void aButtonXP1_Click(object sender, EventArgs e)
        {
            //string ls_where = "", ls_where1 = "";
            plcsch possch = new plcsch();
            possch.RemotingLib = this.RemotingLib;
            possch.HptProp = this.HptProp;
            possch.SysInfo = this.SysInfo;
            possch.Dwnm = "dddw_building_help";
            possch.lstype = "building.name";
            
            if (possch.ShowDialog() == DialogResult.OK)
            {
                if (possch.RItem.Contains("lct"))
                {
                    //dw_rcptlct_main.SetItemDouble(1, "place", Convert.ToDouble(possch.RItem["lct"]));
                }
            }
            
        }

               
      

        private void aButtonXP4_Click(object sender, EventArgs e)
        {
            plcsch possch = new plcsch();
            possch.RemotingLib = this.RemotingLib;
            possch.HptProp = this.HptProp;
            possch.SysInfo = this.SysInfo;
            possch.Dwnm = "dddw_rcptlct_pinv";
            possch.lstype = "rcptlct.name";
            if (possch.ShowDialog() == DialogResult.OK)
            {
                if (possch.RItem.Contains("lct"))
                {
                    //dw_rcptlct_main.SetItemDouble(1, "ptinvprinv", Convert.ToDouble(possch.RItem["lct"]));
                }
            }
        }

        private void dw_rcptlct_main_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == Keys.Enter)
            {
                
            }
        }

        private void dw_rcptlct_main_UE_PreKeyDown_1(object sender, KeyEventArgs e)
        {
            //ADataStore dsch = new ADataStore();
            //dw_rcptlct_main.AcceptText();
            
            //if (dw_rcptlct_main.GetColumnName() == "name")
            //{
            //    uf_DsRetiev("dw_rcptlct_main", " (rcptlctconf.hcode = '" + dw_rcptlct_main.GetItemString(1, "name") + "' or   to_char(rcptlctconf.rcptlct) =  '" + dw_rcptlct_main.GetItemString(1, "name") + "')", dsch);
                
            //    if (dsch.RowCount > 0)
            //    {
            //        dw_rcptlct_main.SetFullState(dsch.GetFullState());

            //        int row = dw_rcptlct_grid.FindRow("rcptlct = " + dw_rcptlct_main.GetItemDouble(1, "rcptlct"), 1, dw_rcptlct_grid.RowCount);
            //        if (row > 0)
            //        {
            //            dw_rcptlct_grid.ScrollToRow(row);
            //            dw_rcptlct_grid.SetRow(row);
            //        }
            //    }

            //}
        }

        private void rcptlctconf_UE_PreNew(object sender, EventArgs e)
        {
            //if (dw_rcptlct_main.ModifiedCount > 0)
            //{
            //    if (MsgBox.Show("RCPT", 16) == DialogResult.Yes)
            //    {
            //        this.OnUE_Save(this, new EventArgs());
            //        //this.Complete = true;
            //    }
            //    else
            //    {
            //        this.Complete = true;
            //    }
            //}
        }

        private void rcptlctconf_UE_Exit(object sender, EventArgs e)
        {
            //if (dw_rcptlct_grid.IsFullState)
            //{
            //    dw_rcptlct_grid.SetRedrawOff();
            //    dw_rcptlct_grid.Reset();
            //    dw_rcptlct_grid.ACreated = false;
            //    dw_rcptlct_grid.SetRedrawOn();
            //}
            //if (dw_rcptlct_main.IsFullState)
            //{
            //    dw_rcptlct_main.SetRedrawOff();
            //    dw_rcptlct_main.Reset();
            //    dw_rcptlct_main.ACreated = false;
            //    dw_rcptlct_main.SetRedrawOn();
            //}
            
        }

        private void rcptlctconf_UE_PreExit(object sender, EventArgs e)
        {
            //dw_rcptlct_main.AcceptText();
            //if (dw_rcptlct_main.ModifiedCount > 0)
            //{
            //    if (MsgBox.Show("RCPT", 16) == DialogResult.Yes)
            //    {
            //        this.OnUE_Save(this, new EventArgs());
            //        //this.Complete = true;
            //    }
            //    else
            //    {
            //        this.Complete = true;
            //    }
            //}
        }

        private void dw_rcptlct_main_ItemChanged(object sender, Sybase.DataWindow.ItemChangedEventArgs e)
        {
            if (e.ColumnName == "cst")
            {
                if (e.Data == "1")
                {
                    //dw_rcptlct_main.SetItemString(1, "nmcancelstf", SysInfo.DspName);
                }
            }
        }
        private void ufResch(double ptcashrec, double freceno)
        {
            //DS_frcfflsend = new ADataStore();
            //DS_frcflbill = new ADataStore();
            //ADataStore ds_sch = new ADataStore();
            //RemoteDw[] rmtDwr = new RemoteDw[6];
            //RemoteDfRet[] rmtRefr = new RemoteDfRet[6];

            //        rmtDwr[0].Name = "dw_frecet_main_rcv";
            //        rmtDwr[0].PBLName = PBLName;
            //        rmtDwr[0].Expression = "  frecetranfl.ptcashrec = " + ptcashrec + " and   frecetranfl.freceno = " + freceno;

            //        rmtDwr[1].Name = "dw_frecet_sptcut_sch";
            //        rmtDwr[1].PBLName = PBLName;
            //        rmtDwr[1].Expression = " frecetranflsend.ptcashrec  = " + ptcashrec + " and    frecetranflsend. freceno = " + freceno;

            //        rmtDwr[2].Name = "dw_frecdoctype_grid";
            //        rmtDwr[2].PBLName = PBLName;
            //        rmtDwr[2].Expression = "  frecetranfldoc.ptcashrec = " + ptcashrec + " and   frecetranfldoc.freceno = " + freceno;

            //        rmtDwr[3].Name = "dw_frecdoctype_grid_2";
            //        rmtDwr[3].PBLName = PBLName;
            //        rmtDwr[3].Expression = "  frecetranfldoc.ptcashrec = " + ptcashrec + " and   frecetranfldoc.freceno = " + freceno;


            //        rmtDwr[4].Name = "dw_frecetranflbill";
            //        rmtDwr[4].PBLName = PBLName;
            //        rmtDwr[4].Expression = "  frecetranflbill.ptcashrec = " + ptcashrec + " and   frecetranflbill.freceno = " + freceno;


            //        rmtDwr[5].Name = "dw_frecsend_grid";
            //        rmtDwr[5].PBLName = PBLName;
            //        rmtDwr[5].Expression = "  frecetranflsend.ptcashrec = " + ptcashrec + " and   frecetranflsend.freceno = " + freceno;

            //        try
            //        {
            //            rmtRefr = this.RemotingLib.GetFullStateDws(rmtDwr);

            //            //rmtRef1 = RemotingLib.GetFullStateDws(rmtDw);


            //            if (!AbsTools.AbsLib.CliLib.rmtMsgErr(rmtRefr)) { return; }


            //            if (rmtRefr[0].RowCount > 0)
            //            {
            //                this.dw_frcmain.SetFullState(rmtRefr[0].FullState);
            //                dw_frcmain.setDataNo("n_freceno");
            //            }

            //            if (rmtRefr[1].FullState != null)
            //            {
            //                this.dw_frcsend.SetFullState(rmtRefr[1].FullState);
            //            }
            //            if (rmtRefr[2].FullState != null)
            //            {
            //                dw_frcpaidby.SetFullState(rmtRefr[2].FullState);

            //            }
            //            if (rmtRefr[3].FullState != null)
            //            {
            //                dw_frcdesp.SetFullState(rmtRefr[3].FullState);
            //                // dw_frcdesp.Reset();

            //            }

            //            if (rmtRefr[4].FullState != null)
            //            {
            //                DS_frcflbill.SetFullState(rmtRefr[4].FullState);
            //                // DS_frcflbill.Reset();

            //            }
            //            if (rmtRefr[5].FullState != null)
            //            {
            //                DS_frcfflsend.SetFullState(rmtRefr[5].FullState);
            //                // DS_frcfflsend.Reset();

            //            }

            //            if (dw_frcsend.RowCount > 0)
            //            {
            //                for (int i = 1; i <= dw_frcsend.RowCount; i++)
            //                {
            //                    dw_frcsend.SetItemDouble(i, "chk", 1);
            //                }
            //            }
            //            dw_frcmain.setDataDateTime("d_frecedate");
            //        }
            //        catch (Exception ex)
            //        {
            //            MsgBox.Show(ex.Message);
            //        }


        }
        private void ufpopup()
        {
            popupsch frmsearch = new popupsch();
            frmsearch.RemotingLib = this.RemotingLib;
            frmsearch.HptProp = this.HptProp;
            frmsearch.SysInfo = this.SysInfo;
            frmsearch.rcptlct = rcptlct;
            DialogResult DigRes = frmsearch.ShowDialog();
            if (DigRes == DialogResult.OK)
            {

                DS_frcfflsend = new ADataStore();
                DS_frcflbill = new ADataStore();
                ADataStore ds_sch = new ADataStore();
                RemoteDw[] rmtDwr = new RemoteDw[6];
                RemoteDfRet[] rmtRefr = new RemoteDfRet[6];
                if (frmsearch.freceno > 0)
                {

                    ufResch(Convert.ToDouble( frmsearch.ptcashrec) ,Convert.ToDouble( frmsearch.freceno));
                    //rmtDwr[0].Name = "dw_frecet_main_rcv";
                    //rmtDwr[0].PBLName = PBLName;
                    //rmtDwr[0].Expression = "  frecetranfl.ptcashrec = " + frmsearch.ptcashrec + " and   frecetranfl.freceno = " + frmsearch.freceno;

                    //rmtDwr[1].Name = "dw_frecet_sptcut";
                    //rmtDwr[1].PBLName = PBLName;
                    //rmtDwr[1].Expression = "  frecetranflsend.ptcashrec = " + frmsearch.ptcashrec + " and   frecetranflsend.freceno = " + frmsearch.freceno;

                    //rmtDwr[2].Name = "dw_frecdoctype_grid";
                    //rmtDwr[2].PBLName = PBLName;
                    //rmtDwr[2].Expression = "  frecetranfldoc.ptcashrec = " + frmsearch.ptcashrec + " and   frecetranfldoc.freceno = " + frmsearch.freceno;

                    //rmtDwr[3].Name = "dw_frecdoctype_grid_2";
                    //rmtDwr[3].PBLName = PBLName;
                    //rmtDwr[3].Expression = "  frecetranfldoc.ptcashrec = " + frmsearch.ptcashrec + " and   frecetranfldoc.freceno = " + frmsearch.freceno;


                    //rmtDwr[4].Name = "dw_frecetranflbill";
                    //rmtDwr[4].PBLName = PBLName;
                    //rmtDwr[4].Expression = "  frecetranflbill.ptcashrec = " + frmsearch.ptcashrec + " and   frecetranflbill.freceno = " + frmsearch.freceno;


                    //rmtDwr[5].Name = "dw_frecsend_grid";
                    //rmtDwr[5].PBLName = PBLName;
                    //rmtDwr[5].Expression = "  frecetranflsend.ptcashrec = " + frmsearch.ptcashrec + " and   frecetranflsend.freceno = " + frmsearch.freceno;

                    //try
                    //{
                    //    rmtRefr = this.RemotingLib.GetFullStateDws(rmtDwr);

                    //    //rmtRef1 = RemotingLib.GetFullStateDws(rmtDw);


                    //    if (!AbsTools.AbsLib.CliLib.rmtMsgErr(rmtRefr)) { return; }


                    //    if (rmtRefr[0].RowCount > 0)
                    //    {
                    //        this.dw_frcmain.SetFullState(rmtRefr[0].FullState);
                    //        dw_frcmain.setDataNo("n_freceno");
                    //    }

                    //    if (rmtRefr[1].FullState != null)
                    //    {
                    //        this.dw_frcsend.SetFullState(rmtRefr[1].FullState);
                    //    }
                    //    if (rmtRefr[2].FullState != null)
                    //    {
                    //        dw_frcpaidby.SetFullState(rmtRefr[2].FullState);

                    //    }
                    //    if (rmtRefr[3].FullState != null)
                    //    {
                    //        dw_frcdesp.SetFullState(rmtRefr[3].FullState);
                    //        // dw_frcdesp.Reset();

                    //    }

                    //    if (rmtRefr[4].FullState != null)
                    //    {
                    //        DS_frcflbill.SetFullState(rmtRefr[4].FullState);
                    //        // DS_frcflbill.Reset();

                    //    }
                    //    if (rmtRefr[5].FullState != null)
                    //    {
                    //        DS_frcfflsend.SetFullState(rmtRefr[5].FullState);
                    //        // DS_frcfflsend.Reset();

                    //    }

                    //    if (dw_frcsend.RowCount > 0)
                    //    {
                    //        for (int i = 1; i <= dw_frcsend.RowCount; i++)
                    //        {
                    //            dw_frcsend.SetItemDouble(i, "chk", 1);
                    //        }
                    //    }
                    //    dw_frcmain.setDataDateTime("d_frecedate");
                        
                    //}
                    //catch (Exception ex)
                    //{
                    //    MsgBox.Show(ex.Message);
                    //}
                }
            }
        }

        private void btnsch_Click(object sender, EventArgs e)
        {
            //DS_frcfflsend = new ADataStore();
            //DS_frcflbill = new ADataStore();
            ADataStore ds_sch = new ADataStore();
            //RemoteDw[] rmtDwr = new RemoteDw[6];
            //RemoteDfRet[] rmtRefr = new RemoteDfRet[6];

            string ls_where = "";

            if (dw_frcmain.IsItemsNull("startdate", "enddate"))
            {
                return;
            }


            if (!dw_frcmain.IsItemNull(1, "pt"))
            {
                if (dw_frcmain.GetItemDouble(1, "pt") == 1)
                {
                    if (ls_where != "") ls_where += " and incpt.an is null ";
                    else ls_where += " incpt.an  is null  ";
                }
                else
                {
                    if (dw_frcmain.GetItemDouble(1, "pt") == 2)
                    {
                        if (ls_where != "") ls_where += " and incpt.an is not null ";
                        else ls_where += " incpt.an  is not null  ";
                    }
                }
            }

            //if (dw_frcmain.IsItemNull(1, "startdate") == false || dw_frcmain.IsItemNull(1, "enddate") == false)
            //{
            //    if (dw_frcmain.IsItemNull(1, "enddate") == true)
            //    {
            //        if (ls_where == "") ls_where = " incpt.incdate  = " + AbsTools.AbsLib.CliLib.ToFilterDateFormat(dw_frcmain.GetItemDate(1, "startdate"));
            //        else ls_where = ls_where + "and  incpt.incdate  =" + AbsTools.AbsLib.CliLib.ToFilterDateFormat(dw_frcmain.GetItemDate(1, "startdate"));
            //        //s_grp25 = "วันที่รับบริการ " + dw_frcmain.GetItemDate(1, "startdate").ToString("dd/MM/") + (dw_frcmain.GetItemDate(1, "startdate").Year + 543);
            //    }
            //    else
            //    {
            //        if (dw_frcmain.IsItemNull(1, "startdate") == true)
            //        {
            //            MsgBox.Show("กรุณาใส่วันที่เเริ่มต้นด้วย");
            //            return;
            //        }
            //        else
            //        {
            //            if (ls_where == "") ls_where = " ( incpt.incdate  between  " + AbsTools.AbsLib.CliLib.ToFilterDateFormat(dw_frcmain.GetItemDate(1, "startdate")) + " and " + AbsTools.AbsLib.CliLib.ToFilterDateFormat(dw_frcmain.GetItemDate(1, "enddate")) + ")";
            //            else ls_where = ls_where + "  and  ( incpt.incdate between  " + AbsTools.AbsLib.CliLib.ToFilterDateFormat(dw_frcmain.GetItemDate(1, "startdate")) + " and " + AbsTools.AbsLib.CliLib.ToFilterDateFormat(dw_frcmain.GetItemDate(1, "enddate")) + ")";
            //            //s_grp25 = "วันที่จำหน่ายตั้งแต่วันที่ " + dw_frcmain.GetItemDate(1, "startdate").ToString("dd/MM/") + (dw_frcmain.GetItemDate(1, "startdate").Year + 543) + "  ถึงวันที่  " + dw_cont.GetItemDate(1, "enddate").ToString("dd/MM/") + (dw_cont.GetItemDate(1, "enddate").Year + 543);
            //        }
            //    }

            //}

            if (!this.dw_frcmain.IsItemNull(1, "startdate"))
            {
                if (ls_where != "")
                {
                    ls_where += " and  (incpt.incdate) >= " + ToFilterDateFormat(this.dw_frcmain.GetItemDateTime(1, "startdate"));
                }
                else { ls_where = " (incpt.incdate)  >= " + ToFilterDateFormat(this.dw_frcmain.GetItemDateTime(1, "startdate")); }
            }
            if (!this.dw_frcmain.IsItemNull(1, "enddate"))
            {
                if (!this.dw_frcmain.IsItemNull(1, "startdate"))
                {
                    if (ls_where != "")
                    {
                        ls_where += " and incpt.incdate <= " + ToFilterDateFormat(this.dw_frcmain.GetItemDateTime(1, "enddate"));
                    }
                    else ls_where = "  incpt.incdate <= " + ToFilterDateFormat(this.dw_frcmain.GetItemDateTime(1, "enddate"));
                }
                else
                {
                    if (ls_where != "")
                    {
                        ls_where += " and incpt.incdate = " + ToFilterDateFormat(this.dw_frcmain.GetItemDateTime(1, "enddate"));
                    }
                    else { ls_where = " incpt.incdate = " + ToFilterDateFormat(this.dw_frcmain.GetItemDateTime(1, "enddate")); }
                }
            }
            else
            {
                if (!this.dw_frcmain.IsItemNull(1, "startdate"))
                {
                    if (ls_where != "")
                    {
                        ls_where += " and incpt.incdate  = " + ToFilterDateFormat(this.dw_frcmain.GetItemDateTime(1, "startdate"));
                    }
                    else ls_where = "  incpt.incdate  = " + ToFilterDateFormat(this.dw_frcmain.GetItemDateTime(1, "startdate"));
                }
            }






            if (!dw_frcmain.IsItemNull(1, "hn"))
            {
                if (ls_where != "") ls_where += " and incpt.hn = " + (dw_frcmain.GetItemDouble(1, "hn"));
                else ls_where += " incpt.hn = " + (dw_frcmain.GetItemDouble(1, "hn"));
            }

            if (!dw_frcmain.IsItemNull(1, "an"))
            {
                if (ls_where != "") ls_where += " and incpt.an = " + (dw_frcmain.GetItemDouble(1, "an"));
                else ls_where += " incpt.an = " + (dw_frcmain.GetItemDouble(1, "an"));
            }
            switch (dw_frcmain.GetItemDouble(1, "lcttype").ToString())
            {
                case "0":
                    if (ls_where != "") ls_where += " and nvl(incpt.spcflag,0)  = 0 ";
                    else ls_where += " nvl(incpt.spcflag,0)  = 0 " ;
                    break;

                case "1":
                    if (ls_where != "") ls_where += " and nvl(incpt.spcflag,0)  = 1 ";
                    else ls_where += " nvl(incpt.spcflag,0)  = 1 ";
                    break;

                case "2":
                    if (ls_where != "") ls_where += " and nvl(incpt.spcflag,0)  = 2 ";
                    else ls_where += " nvl(incpt.spcflag,0)  = 2 ";
                    break;
            }




            uf_SetRetiev("dw_f_incdspht", ls_where, dw_frcsend);

            if (dw_frcsend.RowCount == 0)
            {
                this.MsgBox.Show("RCPT", 10);
            }


            //if (dw_frcmain.IsItemNull(1, "freceno") == false)
            //{
            //   // ls_where = dw_frcmain.GetItemDouble(1, "freceno").ToString();

            //   // uf_DsRetiev("dw_frecet_main_rcv", " frecetranfl.ptcashrec = " + icsndlct + " and  frecetranfl.freceno = " + ls_where, ds_sch);

            //    if (ds_sch.RowCount > 1 || ds_sch.RowCount == 0)
            //    {
            //        ufpopup();
            //    }
            //    else
            //    {
            //        if (ds_sch.RowCount == 1)
            //        {
            //            // ls_where = dw_frcmain.GetItemDouble(1,"freceno").ToString();
            //            ufResch(Convert.ToDouble(icsndlct), dw_frcmain.GetItemDouble(1, "freceno"));

            //        }
            //        else
            //        {
            //            this.MsgBox.Show("RCPT", 10);
            //        }
            //    }


            //}
            //else
            //{
            //    ufpopup();
            //}
           
            dw_frcsend.useFocusIndicator = true;
          
        } 
           

        private void dw_frcmain_ItemChanged(object sender, Sybase.DataWindow.ItemChangedEventArgs e)
        {
            string ls_where = "";
            DateTime dndate = AbsTools.AbsLib.SrvCliLib.GetCurDate().Date;
            if (e.ColumnName == "d_startdate")
            {
                dw_frcmain.SetItemNull(1, "enddate");
                dw_frcmain.setDataDateTime("d_enddate");
            }
            if (e.ColumnName == "d_enddate")
            {
                
                if( e.Data != "")
                {
                    dndate = Convert.ToDateTime( e.Data);

                    //ls_where = "    rcptcut_sptfrect.icsndlct  = " + rcptlct + " and   rcptcut_sptfrect.sptsnddate  > = " + AbsTools.AbsLib.CliLib.ToFilterDateFormat(dw_frcmain.GetItemDate(1, "startdate")) + "  and rcptcut_sptfrect.sptsnddate <= " + AbsTools.AbsLib.CliLib.ToFilterDateFormat(dndate);
                    //uf_SetRetiev("dw_frecet_sptchk", ls_where, dw_frcsend);
                    //dw_frcpaidby.Reset();
                    //dw_frcdesp.Reset();
                    
                   
                    //                                                        
                }
            }
        }

    

        private void dw_frcmain_UE_PreKeyDown(object sender, KeyEventArgs e)
        {
            string ls_where = "";
            this.dw_frcmain.AcceptText();
            if (e.KeyCode == Keys.Enter)
            {
                //if (dw_frcmain.GetColumnName() == "d_enddate")
                //{
                //    //ls_where = "    rcptcut.snddrcvno is null  and rcptcut_sptfrect.frece_no is null    and    rcptcut_sptfrect.icsndlct  = " + rcptlct + " and   rcptcut_sptfrect.sptsnddate  > = " + AbsTools.AbsLib.CliLib.ToFilterDateFormat(dw_frcmain.GetItemDate(1, "startdate")) + "  and rcptcut_sptfrect.sptsnddate <= " + AbsTools.AbsLib.CliLib.ToFilterDateFormat(dw_frcmain.GetItemDate(1, "enddate"));
                //    //uf_SetRetiev("dw_frecet_sptcut", ls_where, dw_frcsend);
                //    ls_where = "    rcptcut_sptfrect.icsndlct  = " + rcptlct + " and   rcptcut_sptfrect.sptsnddate  > = " + AbsTools.AbsLib.CliLib.ToFilterDateFormat(dw_frcmain.GetItemDate(1, "startdate")) + "  and rcptcut_sptfrect.sptsnddate <= " + AbsTools.AbsLib.CliLib.ToFilterDateFormat(dw_frcmain.GetItemDate(1, "enddate"));
                //    uf_SetRetiev("dw_frecet_sptchk", ls_where, dw_frcsend);
                //}


                //if (dw_frcmain.GetColumnName() == "n_freceno")
                //{
                    
                //    ADataStore ds_sch = new ADataStore();
                //     ls_where = "";



                //    if (dw_frcmain.IsItemNull(1, "freceno") == false)
                //    {
                //        ls_where = dw_frcmain.GetItemDouble(1, "freceno").ToString();

                //         uf_DsRetiev("dw_frecet_main_rcv", " frecetranfl.ptcashrec = " + icsndlct + " and  frecetranfl.freceno = " + ls_where, ds_sch);

                //        if (ds_sch.RowCount == 0)
                //        {
                //            ufpopup();
                //        }
                //        else
                //        {
                            
                //                ufResch(Convert.ToDouble(icsndlct), dw_frcmain.GetItemDouble(1, "freceno"));

                            
                //        }


                //    }
                   
                
                //    dw_frcsend.useFocusIndicator = true;
                    
                //}
            }
        }

        private void dw_frcpaidby_UE_PreDropDown(object sender, EventArgs e)
        {
            //DataWindowChild dch;
            //dw_frcpaidby.preDropDown = true;
            //dch = dw_frcpaidby.GetChild("doctype");
            //if (dw_frcpaidby.GetItemDouble(dw_frcpaidby.CurrentRow, "insflag") == 1)
            //{
            //    dch.SetFilter("paidby  = 80");
            //    dch.Filter();
            //}
            //else
            //{
            //    dch.SetFilter("");
            //    dch.Filter();
            //}
        }

      

      
        private void frecrcv_UE_Preview(object sender, EventArgs e)
        {


            PrintRPT(1);
            

        }

        private void PrintRPT(double flag)
        {
            string ls_where = "";
            ADataStore print = new ADataStore();
            RemoteDw[] rmtDws = new RemoteDw[1];
            RemoteDfRet[] rmtRets = new RemoteDfRet[1];

            //for (int i = 1; i <= dw_frcsend.RowCount; i++)
            //{
            //    if (dw_frcsend.GetItemDouble(i, "chk") == 1)
            //    {
            //        if (ls_where == "") ls_where = "'" +dw_frcsend.GetItemString(i, "c_refcutno") +"'";
            //        else ls_where += ",'" + dw_frcsend.GetItemString(i, "c_refcutno") +"'";
            //    }
            //}

            if (dw_frcmain.IsItemsNull("startdate", "enddate"))
            {
                return;
            }


            if (!dw_frcmain.IsItemNull(1, "pt"))
            {
                if (dw_frcmain.GetItemDouble(1, "pt") == 1)
                {
                    if (ls_where != "") ls_where += " and incpt.an is null ";
                    else ls_where += " incpt.an  is null  ";
                }
                else
                {
                    if (dw_frcmain.GetItemDouble(1, "pt") == 2)
                    {
                        if (ls_where != "") ls_where += " and incpt.an is not null ";
                        else ls_where += " incpt.an  is not null  ";
                    }
                }
            }

            //if (dw_frcmain.IsItemNull(1, "startdate") == false || dw_frcmain.IsItemNull(1, "enddate") == false)
            //{
            //    if (dw_frcmain.IsItemNull(1, "enddate") == true)
            //    {
            //        if (ls_where == "") ls_where = " incpt.incdate  = " + AbsTools.AbsLib.CliLib.ToFilterDateFormat(dw_frcmain.GetItemDate(1, "startdate"));
            //        else ls_where = ls_where + "and  incpt.incdate  =" + AbsTools.AbsLib.CliLib.ToFilterDateFormat(dw_frcmain.GetItemDate(1, "startdate"));
            //        //s_grp25 = "วันที่รับบริการ " + dw_frcmain.GetItemDate(1, "startdate").ToString("dd/MM/") + (dw_frcmain.GetItemDate(1, "startdate").Year + 543);
            //    }
            //    else
            //    {
            //        if (dw_frcmain.IsItemNull(1, "startdate") == true)
            //        {
            //            MsgBox.Show("กรุณาใส่วันที่เเริ่มต้นด้วย");
            //            return;
            //        }
            //        else
            //        {
            //            if (ls_where == "") ls_where = " ( incpt.incdate  between  " + AbsTools.AbsLib.CliLib.ToFilterDateFormat(dw_frcmain.GetItemDate(1, "startdate")) + " and " + AbsTools.AbsLib.CliLib.ToFilterDateFormat(dw_frcmain.GetItemDate(1, "enddate")) + ")";
            //            else ls_where = ls_where + "  and  ( incpt.incdate between  " + AbsTools.AbsLib.CliLib.ToFilterDateFormat(dw_frcmain.GetItemDate(1, "startdate")) + " and " + AbsTools.AbsLib.CliLib.ToFilterDateFormat(dw_frcmain.GetItemDate(1, "enddate")) + ")";
            //            //s_grp25 = "วันที่จำหน่ายตั้งแต่วันที่ " + dw_frcmain.GetItemDate(1, "startdate").ToString("dd/MM/") + (dw_frcmain.GetItemDate(1, "startdate").Year + 543) + "  ถึงวันที่  " + dw_cont.GetItemDate(1, "enddate").ToString("dd/MM/") + (dw_cont.GetItemDate(1, "enddate").Year + 543);
            //        }
            //    }

            //}

            if (!this.dw_frcmain.IsItemNull(1, "startdate"))
            {
                if (ls_where != "")
                {
                    ls_where += " and  (incpt.incdate) >= " + ToFilterDateFormat(this.dw_frcmain.GetItemDateTime(1, "startdate"));
                }
                else { ls_where = " (incpt.incdate)  >= " + ToFilterDateFormat(this.dw_frcmain.GetItemDateTime(1, "startdate")); }
            }
            if (!this.dw_frcmain.IsItemNull(1, "enddate"))
            {
                if (!this.dw_frcmain.IsItemNull(1, "startdate"))
                {
                    if (ls_where != "")
                    {
                        ls_where += " and incpt.incdate <= " + ToFilterDateFormat(this.dw_frcmain.GetItemDateTime(1, "enddate"));
                    }
                    else ls_where = "  incpt.incdate <= " + ToFilterDateFormat(this.dw_frcmain.GetItemDateTime(1, "enddate"));
                }
                else
                {
                    if (ls_where != "")
                    {
                        ls_where += " and incpt.incdate = " + ToFilterDateFormat(this.dw_frcmain.GetItemDateTime(1, "enddate"));
                    }
                    else { ls_where = " incpt.incdate = " + ToFilterDateFormat(this.dw_frcmain.GetItemDateTime(1, "enddate")); }
                }
            }
            else
            {
                if (!this.dw_frcmain.IsItemNull(1, "startdate"))
                {
                    if (ls_where != "")
                    {
                        ls_where += " and incpt.incdate  = " + ToFilterDateFormat(this.dw_frcmain.GetItemDateTime(1, "startdate"));
                    }
                    else ls_where = "  incpt.incdate  = " + ToFilterDateFormat(this.dw_frcmain.GetItemDateTime(1, "startdate"));
                }
            }

            //s_grp25 = "วันที่จำหน่ายตั้งแต่วันที่ " + dw_frcmain.GetItemDate(1, "startdate").ToString("dd/MM/") + (dw_frcmain.GetItemDate(1, "startdate").Year + 543) + "  ถึงวันที่  " + dw_cont.GetItemDate(1, "enddate").ToString("dd/MM/") + (dw_cont.GetItemDate(1, "enddate").Year + 543);




            if (!dw_frcmain.IsItemNull(1, "hn"))
            {
                if (ls_where != "") ls_where += " and incpt.hn = " + (dw_frcmain.GetItemDouble(1, "hn"));
                else ls_where += " incpt.hn = " + (dw_frcmain.GetItemDouble(1, "hn"));
            }

            if (!dw_frcmain.IsItemNull(1, "an"))
            {
                if (ls_where != "") ls_where += " and incpt.an = " + (dw_frcmain.GetItemDouble(1, "an"));
                else ls_where += " incpt.an = " + (dw_frcmain.GetItemDouble(1, "an"));
            }
            switch (dw_frcmain.GetItemDouble(1, "lcttype").ToString())
            {
                case "0":
                    if (ls_where != "") ls_where += " and nvl(incpt.spcflag,0)  = 0 ";
                    else ls_where += " nvl(incpt.spcflag,0)  = 0 ";
                    break;

                case "1":
                    if (ls_where != "") ls_where += " and nvl(incpt.spcflag,0)  = 1 ";
                    else ls_where += " nvl(incpt.spcflag,0)  = 1 ";
                    break;

                case "2":
                    if (ls_where != "") ls_where += " and nvl(incpt.spcflag,0)  = 2 ";
                    else ls_where += " nvl(incpt.spcflag,0)  = 2 ";
                    break;
            }

            //ls_where = "rcptcut.sptcash||rcptcut.sptsndno in( " + ls_where +")";



            UM_SetPrinterRCPT();


            rmtDws[0].Name = "dw_rpt_incdspht";
            rmtDws[0].PBLName = PBLName;
            rmtDws[0].Expression = ls_where ;
           
            try
            {
                rmtRets = this.RemotingLib.GetFullStateDws(rmtDws);
                print.SetFullState(rmtRets[0].FullState);
                if (this._HstPrinterRCPT.Contains("printernm"))
                { print.Modify("DataWindow.Printer='" + this._HstPrinterRCPT["printernm"].ToString() + "'"); }
                
                    if (rmtRets[0].FullState != null)
                    {
                        if (print.CurrentRow > 0)
                        {
                            if (flag == 1)
                            {
                               this.AMDIParent.OpenReport(print.GetFullState());
                            }
                            else
                            {
                                print.Print();
                            }
                        }
                    }
                
            }
            catch (Exception err)
            {
                this.Cursor = Cursors.Default;
                throw err;
            }
        }

        private void frecsendchk_UE_Print(object sender, EventArgs e)
        {
            //PrintRPT(2);
        }

       


    }
}
