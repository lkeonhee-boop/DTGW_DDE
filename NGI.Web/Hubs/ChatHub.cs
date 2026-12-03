using Microsoft.AspNet.SignalR;
using NGI.Common.Resources;
using NGI.Core;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace NGI.Web.Hubs
{
    public class ChatHub : Hub
    {
        public void ConnectUser(int roomID, int accountID)
        {
            var id = Context.ConnectionId;
            using (var db = new GroupwareEntities())
            {
                var lu = db.RoomAccount.Where(m => m.AccountID == accountID && m.RoomServiceID == roomID).FirstOrDefault();
                if (lu != null)
                {
                    //lu.ConnectionId = id;
                    lu.AccountState = 1;
                    db.Entry(lu).State = EntityState.Modified;
                    db.SaveChanges();
                }
            }

            RefreshRoomInfo(roomID);
            //입장에 따른 챗방인원에 인원구성 업데이트
        }

        public void RefreshRoomInfo(int roomID)
        {
            using (var db = new GroupwareEntities())
            {
                var cus = db.RoomAccount.Where(m => m.RoomServiceID == roomID).ToList();
                foreach (var cu in cus)
                {
                    if (!string.IsNullOrEmpty(cu.ConnectionId))
                    {
                        Clients.Client(cu.ConnectionId).RefreshRoomInfo(roomID);
                    }

                }
            }

        }


        public void DenyInvited(int accountID, int roomID)
        {
            using (var db = new GroupwareEntities())
            {
                var rc = db.RoomAccount.Where(m => m.RoomServiceID == roomID && m.AccountID == accountID).FirstOrDefault();
                if (rc != null)
                {
                    rc.AccountState = 2;
                    db.Entry(rc).State = EntityState.Modified;
                    db.SaveChanges();
                }
            }

            RefreshRoomInfo(roomID);
        }

        public override Task OnDisconnected(bool stopCalled)
        {
            var id = Context.ConnectionId;
            using (var db = new GroupwareEntities())
            {
                var lu = db.RoomAccount.Where(m => m.ConnectionId == id).FirstOrDefault();
                if (lu != null)
                {
                    int exitCustomerID = lu.AccountID;
                    int roomID = lu.RoomServiceID;
                    ExitRoom(roomID, exitCustomerID);

                }

            }

            return base.OnDisconnected(stopCalled);
        }


        public void ExitRoom(int roomID, int accountID)
        {

            using (var db = new GroupwareEntities())
            {
                var rcs = db.RoomAccount.Where(m => m.RoomServiceID == roomID && m.AccountID == accountID).ToList();
                if (rcs != null)
                {
                    try
                    {
                        //낙관적 동시성 회피
                        db.RoomAccount.RemoveRange(rcs);
                        db.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        var text = ex.Message;
                    }

                }

                var cus = db.RoomAccount.Where(m => m.RoomServiceID == roomID && m.AccountState == 1).ToList();
                if (cus.Count() > 0)
                {
                    string exitName = db.Account.Where(m => m.ID == accountID).Select(m => m.AccountName).FirstOrDefault();
                    string exitMessage = exitName + _Language.Get("님이 퇴장하셨습니다");

                    SendMessage(roomID, accountID, exitMessage);

                    RefreshRoomInfo(roomID);
                }
                else
                {
                    var room = db.RoomService.Find(roomID);
                    if (room != null)
                    {
                        try
                        {
                            //낙관적 동시성 회피
                            db.RoomService.Remove(room);
                            db.SaveChanges();
                        }
                        catch (Exception ex)
                        {
                            var text = ex.Message;
                        }

                    }


                }


            }
        }


        public void SendMessage(int roomID, int accountID, string message)
        {
            var toDay = DateTime.Now.ToString("HH:mm");
            string senderImg = "/Content/Images/Icon/profile2.png";
            string sendDepartment = "";
            string sendName = "";

            using (var db = new GroupwareEntities())
            {
                var account = db.Account.Find(accountID);
                sendName = account.AccountName;
                sendDepartment = account.Department.DepartmentName;
                var detail = account.AccountDetail.FirstOrDefault();
                if (detail != null)
                {
                    if (!string.IsNullOrEmpty(detail.ImagePath))
                    {
                        senderImg = detail.ImagePath;
                    }
                }

                var rcs = db.RoomAccount.Where(m => m.RoomServiceID == roomID && m.AccountState == 1).ToList();
                foreach (var rc in rcs)
                {
                    string id = rc.ConnectionId;
                    if (!string.IsNullOrEmpty(id))
                    {
                        Clients.Client(id).ReceiveMessage(accountID, sendName, senderImg, sendDepartment, message, toDay);
                    }

                }
            }
        }

        public void ViewAttachFile(int roomID, int accountID, int firstAttachID)
        {
            using (var db = new GroupwareEntities())
            {
                var rcID = db.RoomAccount.Where(m => m.RoomServiceID == roomID && m.AccountID == accountID).Select(m => m.ID).FirstOrDefault();
                if (rcID != 0)
                {
                    var ras = db.RoomAccountAttachment.Where(m => m.ID >= firstAttachID && m.RoomAccountID == rcID).ToList();
                    string message = "";
                    foreach (var item in ras)
                    {
                        //이미지파일이면 => img태그로 message, 아니면...그냥???

                        string[] chkStr = item.FileName.Split('.');

                        switch (chkStr[1].ToLower())
                        {
                            case "png":
                            case "gif":
                            case "jpg":
                            case "jpeg":
                            case "bmp":
                                message = "<img src='" + item.FilePath + "' /><div style='width:100%;text-align:left;padding:8px;'>" + item.FileName + "</div><div class='clearfix ChatRoomMessageViewImgBtnWrap'><div class='LoginAccountsListDivChk ChatRoomMessageViewImgBtnChk'><input type='checkbox' name='chatAttachFile' id='chatAttachFile_" + item.ID + "' value='" + item.ID + "' /><label for='chatAttachFile_" + item.ID + "' class='NS'><span class='LoginAccountsListDivChkBox'></span></label></div><div class='ChatRoomMessageViewImgBtn'><button class='ChatRoomMessageBtn' onclick='downLoadFile(" + item.ID + ")'><i class='glyphicon glyphicon-download-alt ChatRoomIcon'></i>파일 다운로드</button></div></div>";
                                break;
                            case "docx":
                            case "doc":
                                message = "<img src='/Content/Images/board/word2.png' /><div style='width:100%;text-align:left;padding:8px;'>" + item.FileName + "</div><div class='clearfix ChatRoomMessageViewImgBtnWrap'><div class='LoginAccountsListDivChk ChatRoomMessageViewImgBtnChk'><input type='checkbox' name='chatAttachFile' id='chatAttachFile_" + item.ID + "' value='" + item.ID + "' /><label for='chatAttachFile_" + item.ID + "' class='NS'><span class='LoginAccountsListDivChkBox'></span></label></div><div class='ChatRoomMessageViewImgBtn'><button class='ChatRoomMessageBtn' onclick='downLoadFile(" + item.ID + ")'><i class='glyphicon glyphicon-download-alt ChatRoomIcon'></i>파일 다운로드</button></div></div>";
                                break;
                            case "xls":
                            case "xlsx":
                                message = "<img src='/Content/Images/board/xls2.png' /><div style='width:100%;text-align:left;padding:8px;'>" + item.FileName + "</div><div class='clearfix ChatRoomMessageViewImgBtnWrap'><div class='LoginAccountsListDivChk ChatRoomMessageViewImgBtnChk'><input type='checkbox' name='chatAttachFile' id='chatAttachFile_" + item.ID + "' value='" + item.ID + "' /><label for='chatAttachFile_" + item.ID + "' class='NS'><span class='LoginAccountsListDivChkBox'></span></label></div><div class='ChatRoomMessageViewImgBtn'><button class='ChatRoomMessageBtn' onclick='downLoadFile(" + item.ID + ")'><i class='glyphicon glyphicon-download-alt ChatRoomIcon'></i>파일 다운로드</button></div></div>";
                                break;
                            case "ppt":
                            case "pptx":
                                message = "<img src='/Content/Images/board/ppt2.png' /><div style='width:100%;text-align:left;padding:8px;'>" + item.FileName + "</div><div class='clearfix ChatRoomMessageViewImgBtnWrap'><div class='LoginAccountsListDivChk ChatRoomMessageViewImgBtnChk'><input type='checkbox' name='chatAttachFile' id='chatAttachFile_" + item.ID + "' value='" + item.ID + "' /><label for='chatAttachFile_" + item.ID + "' class='NS'><span class='LoginAccountsListDivChkBox'></span></label></div><div class='ChatRoomMessageViewImgBtn'><button class='ChatRoomMessageBtn' onclick='downLoadFile(" + item.ID + ")'><i class='glyphicon glyphicon-download-alt ChatRoomIcon'></i>파일 다운로드</button></div></div>";
                                break;
                            case "zip":
                                message = "<img src='/Content/Images/board/zip2.png' /><div style='width:100%;text-align:left;padding:8px;'>" + item.FileName + "</div><div class='clearfix ChatRoomMessageViewImgBtnWrap'><div class='LoginAccountsListDivChk ChatRoomMessageViewImgBtnChk'><input type='checkbox' name='chatAttachFile' id='chatAttachFile_" + item.ID + "' value='" + item.ID + "' /><label for='chatAttachFile_" + item.ID + "' class='NS'><span class='LoginAccountsListDivChkBox'></span></label></div><div class='ChatRoomMessageViewImgBtn'><button class='ChatRoomMessageBtn' onclick='downLoadFile(" + item.ID + ")'><i class='glyphicon glyphicon-download-alt ChatRoomIcon'></i>파일 다운로드</button></div></div>";
                                break;
                            case "pdf":
                                message = "<img src='/Content/Images/board/pdf2.png' /><div style='width:100%;text-align:left;padding:8px;'>" + item.FileName + "</div><div class='clearfix ChatRoomMessageViewImgBtnWrap'><div class='LoginAccountsListDivChk ChatRoomMessageViewImgBtnChk'><input type='checkbox' name='chatAttachFile' id='chatAttachFile_" + item.ID + "' value='" + item.ID + "' /><label for='chatAttachFile_" + item.ID + "' class='NS'><span class='LoginAccountsListDivChkBox'></span></label></div><div class='ChatRoomMessageViewImgBtn'><button class='ChatRoomMessageBtn' onclick='downLoadFile(" + item.ID + ")'><i class='glyphicon glyphicon-download-alt ChatRoomIcon'></i>파일 다운로드</button></div></div>";
                                break;
                            case "hwp":
                                message = "<img src='/Content/Images/board/hwp2.png' /><div style='width:100%;text-align:left;padding:8px;'>" + item.FileName + "</div><div class='clearfix ChatRoomMessageViewImgBtnWrap'><div class='LoginAccountsListDivChk ChatRoomMessageViewImgBtnChk'><input type='checkbox' name='chatAttachFile' id='chatAttachFile_" + item.ID + "' value='" + item.ID + "' /><label for='chatAttachFile_" + item.ID + "' class='NS'><span class='LoginAccountsListDivChkBox'></span></label></div><div class='ChatRoomMessageViewImgBtn'><button class='ChatRoomMessageBtn' onclick='downLoadFile(" + item.ID + ")'><i class='glyphicon glyphicon-download-alt ChatRoomIcon'></i>파일 다운로드</button></div></div>";
                                break;
                            case "mp4":
                                message = "<div id='player_" + item.ID + "'></div><div style='width:100%;text-align:left;padding:8px;'>" + item.FileName + "</div><div class='clearfix ChatRoomMessageViewImgBtnWrap'><div class='LoginAccountsListDivChk ChatRoomMessageViewImgBtnChk'><input type='checkbox' name='chatAttachFile' id='chatAttachFile_" + item.ID + "' value='" + item.ID + "' /><label for='chatAttachFile_" + item.ID + "' class='NS'><span class='LoginAccountsListDivChkBox'></span></label></div><div class='ChatRoomMessageViewImgBtn'><button class='ChatRoomMessageBtn' onclick='downLoadFile(" + item.ID + ")'><i class='glyphicon glyphicon-download-alt ChatRoomIcon'></i>파일 다운로드</button></div></div><script>jwplayer('player_" + item.ID + "').setup({ file: '" + item.FilePath + "', title: '" + item.FileName + "', width: '300px', autostart: false, logo: { file: '/Content/Images/logo.png' }, mute: false, repeat: false, aspectratio: '16:9' });</script>";
                                break;
                            default:
                                message = "<img src='/Content/Images/board/txt2.png' /><div style='width:100%;text-align:left;padding:8px;'>" + item.FileName + "</div><div class='clearfix ChatRoomMessageViewImgBtnWrap'><div class='LoginAccountsListDivChk ChatRoomMessageViewImgBtnChk'><input type='checkbox' name='chatAttachFile' id='chatAttachFile_" + item.ID + "' value='" + item.ID + "' /><label for='chatAttachFile_" + item.ID + "' class='NS'><span class='LoginAccountsListDivChkBox'></span></label></div><div class='ChatRoomMessageViewImgBtn'><button class='ChatRoomMessageBtn' onclick='downLoadFile(" + item.ID + ")'><i class='glyphicon glyphicon-download-alt ChatRoomIcon'></i>파일 다운로드</button></div></div>";
                                break;
                        }

                        SendMessage(roomID, accountID, message);
                    }
                }
            }
        }

    }
}