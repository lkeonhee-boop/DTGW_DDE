//다국어 변경 이벤트
//var lanChange = function (lan) {
//    var url = '/AjaxData/LanguageChange';
//    $.ajax({
//        type: "POST",
//        url: url,
//        data: { lan: lan }
//    }).done(function (result) {
//        location.reload();
//    });
//};


//파일 업로드 플러그인 생성 태그 확인 후 css 디자인 필요.
//$('input file id').s3FileUpload();
//$('input file id').s3FileUpload({option});
//submit 이벤트 정의 필요 json data 를 전달 할수 있음 Defualt : 파일만...
//fileCount 파일 태그에 등록된 파일 수 를 알수 있음.
//distory 파일 태그및 입력된 파일 수를 초기화 함.

$.fn.extend({
    fileUploader: function (opt) {
        var files = [];
        var totalByte = 0;
        var bytesToSize = function (bytes) {
            var sizes = ['Bytes', 'KB', 'MB', 'GB', 'TB'];
            if (bytes === 0) return '0 Byte';
            var i = parseInt(Math.floor(Math.log(bytes) / Math.log(1024)));
            return Math.round(bytes / Math.pow(1024, i), 2) + ' ' + sizes[i];
        };
        var $inputFile = $(this);
        var isMultiple = $inputFile.attr('multiple') === undefined ? false : true;
        var tagName = opt === undefined || opt.tagName === undefined ? "Choose file" : opt.tagName;
        var idName = opt === undefined || opt.idName === undefined ? "" : opt.idName;
        var isExt = opt === undefined || opt.ext === undefined ? ['gif', 'png', 'jpg', 'jpeg', 'png', 'zip', '7z', 'pdf', 'xls', 'xlsx', 'doc', 'docx', 'csv', 'hwp', 'mp3', 'mp4', 'txt', 'ppt', 'pptx', 'wmv', 'msg'] : opt.ext;
       
        var ExtErrorMessage = opt === undefined || opt.ExtErrorMessage === undefined ? "File type can not be uploaded!" : opt.ExtErrorMessage;
        var maxCount = opt === undefined || opt.maxCount === undefined ? 1000 : opt.maxCount;
        var maxSize = opt === undefined || opt.maxSize === undefined ? 1073741824 : opt.maxSize;
        var nofilesMessage = opt === undefined || opt.nofilesMessage === undefined ? "No files." : opt.nofilesMessage;
        var countOverMessage = opt === undefined || opt.countOverMessage === undefined ? maxCount + " The number of file uploads has been exceeded." : opt.countOverMessage;
        var sameFileMessage = opt === undefined || opt.sameFileMessage === undefined ? "This file is already selected!" : opt.sameFileMessage;
        var maxSizeMessage = opt === undefined || opt.maxSizeMessage === undefined ? "File upload capacity exceeded. " + bytesToSize(maxSize) + "." : opt.maxSizeMessage;
        var callbackFunc = opt === undefined || opt.callbackFunc === undefined ? null : opt.callbackFunc;
        var url = opt === undefined || opt.url === undefined ? '/SharedUI/FileUpload' : opt.url;
        var width = opt === undefined || opt.url === undefined ? '100%' : opt.width;

        $inputFile.hide();
        var fileTagId = $(this).attr('id');
        //var label = '<label class="custom-file-label" for="' + fileTagId + '">' + tagName + '</label>';
        var tag = $('<div class="custom-file" style="width:' + width + ';height:0px;" />');
        //tag.append(label);
        this.before(tag).after($('<div class="CreateAttachGrid clearfix"/>'));
        var $info = $inputFile.next();
        $info.before($("<div id='upload-file-message' />"));
        var $message = $info.prev();


        $inputFile.change(function () {
            fileChange();
        });
        $info.on('click', 'button', function () {
            var ns = $('#file_info button').index($(this));
            var delID = $(this).val();
            $('#' + delID).remove();

            var delFileSize = parseInt($(this).attr("fileSize"));
            totalByte = totalByte - delFileSize;
            var totalByteSize = bytesToSize(totalByte);
            $('#fileTotalByte_' + idName).text("Now " + totalByteSize);
            files.splice(ns, 1);

            if (files.length == 0) {
                totalByte = 0;
                var totalByteSize = bytesToSize(totalByte);
                $('#fileTotalByte_').text("Now " + totalByteSize);
            }
            //console.log(ns + " , " + files.length);
        });

        var errorMessage = function (msg) {
            var tag = ' <span class="sm_comment text-danger">* ' + msg + '. </span>';
            $message.show().html(tag);
            setTimeout(function () {
                $message.hide(500);
            }, 2000);
            files = [];
            $info.empty();
            var totalByteSize = bytesToSize(0);
            $('#fileTotalByte_' + idName).text("Now " + totalByteSize);
        };

        var indexI = 0;
        var fileChange = function () {
            if (isMultiple === false) {
                files = []; $info.empty();
            }
            var count = $inputFile[0].files.length;
            if (count + files.length > maxCount) {
                errorMessage(countOverMessage);
                $inputFile.val('');
                return false;
            }
            if (count + files.length < 1) {
                errorMessage(nofilesMessage);
                $inputFile.val('');
                return false;
            }
            var n = $info.find('[data-file-name]');
            var names = [];

            $.each(n, function (idx, val) {
                names.push($(val).data('file-name'));
            });

            totalByte = 0;//초기화 값 필요
            for (let index = 0; index < $inputFile[0].files.length; index++) {
                tag = "";
                let file = $inputFile[0].files[index];
                totalByte = totalByte + parseInt(file.size);

                if (totalByte > maxSize) {
                    errorMessage(maxSizeMessage);
                    $inputFile.val('');
                    return false;
                }

                var name = file.name;

                if (names !== null && names !== undefined && names.length > 0) {

                    if ($.inArray(name, names) !== -1) {
                        errorMessage(sameFileMessage);
                        $inputFile.val('');
                        return false;
                    }
                }
                if (name !== "" && name !== undefined) {
                    var ext = name.split('.').pop().toLowerCase();
                    if ($.inArray(ext, isExt) === -1) {
                        errorMessage(ExtErrorMessage);
                        $inputFile.val('');
                        return false;
                    }
                }

                var totalByteSize = bytesToSize(totalByte);
                $('#fileTotalByte_' + idName).text("Now " + totalByteSize);

                var reader = new FileReader();
                reader.onload = function (e) {
                    var size = bytesToSize(file.size);

                    if (file.type.match("image.*")) {

                        tag = "<div class='CreateAttachDiv' id='uploadFileWrap_" + indexI + "_" + idName + "' data-file-name='" + file.name + "' data-file='" + files.length + "'><table class='CreateAttachDivTitleTb'><tr><td scope='col' width='*' class='tdEllipsis'><div class='CreateAttachChkDiv'><input type='checkbox' id='CreateAttachchk_" + indexI + "_" + idName + "' name='includeContentFiles_" + idName + "' value='" + file.name + "' /><label for='CreateAttachchk_" + indexI + "_" + idName + "' class='NS'><i class='glyphicon glyphicon-ok'></i>Mark in the body</label></div></td><td scope='col' width='26px'><button type='button' value='uploadFileWrap_" + indexI + "_" + idName + "' fileSize='" + file.size + "' class='CreateAttachhBtn'><i class='glyphicon glyphicon-remove'></i></button></td></tr></table><div class='CreateAttachDivContent'><table class='CreateAttachDivContentTb'><tr><td rowspan='2' scope='col' width='53px' class='tLeft AttachDivImg'><img src=\"" + e.target.result + "\"/></td><td scope='col' width='*' class='tLeft tdEllipsis tBottom'>" + file.name + "</td></tr><tr><td class='tLeft tdEllipsis tTop'><span class='AttachDateC'>" + size + "</span></td></tr></table></div></div>"

                        $info.append(tag);
                    } else {
                        var chkExt = file.name.split('.');
                        var fileImg = "txt2.png";
                        switch (chkExt[1].toLowerCase()) {
                            case 'docx':
                            case 'doc':
                                fileImg = "word2.png";
                                break;
                            case 'xls':
                            case 'xlsx':
                                fileImg = "xls2.png";
                                break;
                            case 'ppt':
                            case 'pptx':
                                fileImg = "ppt2.png";
                                break;
                            case 'mp4':
                                fileImg = "wmv2.png";
                                break;
                            case 'zip':
                                fileImg = "zip2.png";
                                break;
                            case 'pdf':
                                fileImg = "pdf2.png";
                                break;
                            case 'hwp':
                                fileImg = "hwp2.png";
                                break;
                        }

                        if (chkExt[1].toLowerCase() == 'mp4') {
                            tag = "<div class='CreateAttachDiv' id='uploadFileWrap_" + indexI + "_" + idName + "' data-file-name='" + file.name + "' data-file='" + files.length + "'><table class='CreateAttachDivTitleTb'><tr><td scope='col' width='*' class='tdEllipsis'><div class='CreateAttachChkDiv'><input type='checkbox' id='CreateAttachchk_" + indexI + "_" + idName + "' name='includeContentFiles_" + idName + "' value='" + file.name + "' /><label for='CreateAttachchk_" + indexI + "_" + idName + "' class='NS'><i class='glyphicon glyphicon-ok'></i>Mark in the body</label></div></td><td scope='col' width='26px'><button type='button' value='uploadFileWrap_" + indexI + "_" + idName + "' fileSize='" + file.size + "' class='CreateAttachhBtn'><i class='glyphicon glyphicon-remove'></i></button></td></tr></table><div class='CreateAttachDivContent'><table class='CreateAttachDivContentTb'><tr><td rowspan='2' scope='col' width='53px' class='tLeft AttachDivImg'><img src='/Content/Images/board/" + fileImg + "'/></td><td scope='col' width='*' class='tLeft tdEllipsis tBottom'>" + file.name + "</td></tr><tr><td class='tLeft tdEllipsis tTop'><span class='AttachDateC'>" + size + "</span></td></tr></table></div></div>"
                        } else {
                            tag = "<div class='CreateAttachDiv' id='uploadFileWrap_" + indexI + "_" + idName + "' data-file-name='" + file.name + "' data-file='" + files.length + "'><table class='CreateAttachDivTitleTb'><tr><td scope='col' width='*'></td><td scope='col' width='26px'><button type='button' value='uploadFileWrap_" + indexI + "_" + idName + "' fileSize='" + file.size + "' class='CreateAttachhBtn'><i class='glyphicon glyphicon-remove'></i></button></td></tr></table><div class='CreateAttachDivContent'><table class='CreateAttachDivContentTb'><tr><td rowspan='2' scope='col' width='53px' class='tLeft AttachDivImg'><img src='/Content/Images/board/" + fileImg + "'/></td><td scope='col' width='*' class='tLeft tdEllipsis tBottom'>" + file.name + "</td></tr><tr><td class='tLeft tdEllipsis tTop'><span class='AttachDateC'>" + size + "</span></td></tr></table></div></div>"
                        }

                        $info.append(tag);
                    }

                    indexI = indexI + 1;

                }
                reader.readAsDataURL(file);

                files.push(file);
            }

            $inputFile.val('');
        };

        // 기존 업로드 된 파일 수정시 맥스 파일카운트 새로고침
        var changeFileCount = function (count) {
            maxCount = count;
        };

        return {
            changeFileCount: changeFileCount,
            submit: function (params) {
                var _data = new FormData();
                if (params !== undefined) {
                    $.each(params, function (k, v) {
                        _data.append(k, v);
                    });
                }

                var includeFileNames = [];
                $('input[name="includeContentFiles_' + idName + '"]:checked').each(function () {
                    includeFileNames.push($(this).attr("value"));
                });
                _data.append('includeFileName', includeFileNames);

                $.each(files, function (idx, val) {
                    _data.append('postFile', val);
                });

                $.ajax({
                    type: "POST",
                    url: url,
                    contentType: false,
                    processData: false,
                    data: _data
                    //async: false
                }).done(function (result) {
                    if (callbackFunc !== undefined)
                        window[callbackFunc]();
                    files = []; $info.empty();
                }).fail(function (xhr) {
                    alert("Document was saved, but file upload failed");
                    if (callbackFunc !== undefined)
                        window[callbackFunc]();
                    files = []; $info.empty();
                });
            },
            fileCount: function () {
                return files.length;
            },
            distory: function () {
                $inputFile.val('');
                files = [];
                $info.empty();
            }
        };
    }
});

function layOutView() {
    var height = document.getElementsByTagName("HTML")[0].scrollHeight;
    $('#all_body').css("display", "block");
    $('#all_body').css("height", height);
}

function layOutView2() {//전자결재용
    var height = document.getElementsByTagName("HTML")[0].scrollHeight;
    $('#all_body2').css("display", "block");
    $('#all_body2').css("height", height);
    $('#popUpLayer5').css("display", "block");
}

function layerCloseMain() {
    $('#popUpLayer1').html("");
    $('#popUpLayer2').html("");
    $('#popUpLayer3').html("");
    $('#popUpLayer4').html("");
    $('#popUpLayer5').css("display", "none");

    $('#all_body').css("display", "none");
    $('#all_body').css("z-index", 1000001);
    $('#all_body2').css("display", "none");
    $('#all_body2').css("z-index", 1000001);
}

function resize() {
    var heights = window.innerHeight;
    $('#all_body').css("height", heights);
    $('#all_body2').css("height", heights);
    $('#leftTopMenuWrap').css("height", (heights - 50));
}

resize();
window.onresize = function () {
    resize();
};


function viewMenuBox(id) {
    //0:좌측, 1:바닥

    var left = jQuery(document.getElementById('menuView')).offset().left;

    if (id == "0") {
        if (parseInt(left) == 0) {
            $('#menuView').animate({ left: "-450px" }, 150, function () {
                $('#menuView').html("");
            });

        } else {
            $('#loading').show();
            $.ajax({
                type: "GET",
                cache: false,
                url: "/Menu/WindowLeftMenu",
                success: function (str) {
                    $('#menuView').html(str);
                    $('#menuView').animate({ left: "0px" }, 150);
                    $('#loading').hide();
                },
                error: function (jqXHR, textStatus, errorThrown) {
                    $('#loading').hide();
                    alert("An error has occurred");
                }
            });
        }
    } else {
        if (parseInt(left) == 0) {
            var theToggle = document.getElementById('toggle');
            toggleClass(theToggle, 'on');

            $('#menuView').animate({ left: "-450px" }, 150, function () {
                $('#menuView').html("");
            });
        }

    }


    //옵션에 따라 존재하는 경우에 처리
    if ($("#entView").length) {
        var rt = ($(window).width() - ($('#entView').offset().left + $('#entView').outerWidth()));
        if (parseInt(rt) == 0) {
            openEntView();
        }
    }

}

function callProfile() {
    layOutView();

    $('#loading').show();
    $.ajax({
        type: "GET",
        cache: false,
        url: "/Main/EditProfile",
        success: function (str) {
            $('#popUpLayer1').html(str);
            $('#loading').hide();
        },
        error: function (jqXHR, textStatus, errorThrown) {
            $('#loading').hide();
            alert("An error has occurred");
        }
    });
}


function callAccountInformation(accountID) {
    layOutView();

    $('#loading').show();
    $.ajax({
        type: "POST",
        cache: false,
        data: { accountID: accountID },
        url: "/Main/AccountInformation",
        success: function (str) {
            $('#popUpLayer3').html(str);
            $('#loading').hide();
        },
        error: function (jqXHR, textStatus, errorThrown) {
            $('#loading').hide();
            alert("An error has occurred");
        }
    });
}



//@* 아래 자바스크립트는 레이아웃에 구현되어야 함 공용조직도 호출시 사용 *@
function changeOrganizationTreeAllow(viewIdentity, flag) {
    switch (parseInt(flag)) {
        case 0:
            $("#imgOpen_" + viewIdentity).css("display", "none");
            $("#imgClose_" + viewIdentity).css("display", "block");
            break;
        case 1:
            $("#imgOpen_" + viewIdentity).css("display", "block");
            $("#imgClose_" + viewIdentity).css("display", "none");
            break;
    }
}

function sendOrganizationTree(deptID, accountID, viewIdentity, returnVal) {
    $("[name=organizationListSelect_" + returnVal + "]").removeClass();
    $("[name=organizationListSelect_" + returnVal + "]").addClass("OrganizationTreeFolder OrganizationTreeFolder1");
    $("#classWrap_" + viewIdentity).addClass("OrganizationTreeFolder OrganizationTreeFolder1 OrganizationTreeSelect");

    $('#select_' + returnVal).val(viewIdentity);
    var functionName = returnVal + "_receiveOrganizationTree";
    if (typeof this[functionName] != "undefined") {
        //사용하는 쪽에서 구현
        window[functionName](deptID, accountID, viewIdentity);
    }
}

function callOrganizationAccountTree(useType, viewType, returnVal, deptID, viewIdentity) {
    if (viewType == "Dept") {
        $('#loading').show();
        $.ajax({
            type: "GET",
            cache: false,
            data: { useType: useType, viewType: viewType, returnVal: returnVal, deptID: deptID },
            url: "/SharedUI/OrganizationDeptTree",
            success: function (str) {
                $('#' + viewIdentity).html(str);
                $('#loading').hide();
            },
            error: function (jqXHR, textStatus, errorThrown) {
                alert("An error has occurred");
                $('#loading').hide();
            }
        });
    } else {
        $('#loading').show();
        $.ajax({
            type: "GET",
            cache: false,
            data: { useType: useType, returnVal: returnVal, deptID: deptID },
            url: "/SharedUI/OrganizationAccountTree",
            success: function (str) {
                $('#' + viewIdentity).html(str);
                $.ajax({
                    type: "GET",
                    cache: false,
                    data: { useType: useType, viewType: viewType, returnVal: returnVal, deptID: deptID },
                    url: "/SharedUI/OrganizationDeptTree",
                    success: function (str) {
                        $('#' + viewIdentity).append(str);
                        $('#loading').hide();
                    },
                    error: function (jqXHR, textStatus, errorThrown) {
                        alert("An error has occurred");
                        $('#loading').hide();
                    }
                });

            },
            error: function (jqXHR, textStatus, errorThrown) {
                alert("An error has occurred");
                $('#loading').hide();
            }
        });
    }
}
//@* 자바스크립트는 레이아웃에 구현되어야 함 공용조직도 호출시 사용 *@

//직원-주소록선택 창 열기/닫기 함수
function openSelectMemberWindow(viewTypeSharedUI, returnWindow, returnManuName) {
    var chkHeight = $('#selectMemberWindow').height();

    var chkOpen = false;
    if (chkHeight == 0) {
        chkOpen = true;
    } else {
        var useReturnName = $('#callReturnWindow').val();
        if (useReturnName != returnWindow) {
            if (confirm("The Select Employee window is already called for another purpose.\n Would you like to call the Select Employee window anew?")) {
                chkOpen = true;
            } else {
                return false;
            }
        } else {
            alert("Employee selection window is already open.");
            return false;
        }
    }

    if (chkOpen) {
        $('#loading').show();
        $.ajax({
            type: "GET",
            cache: false,
            data: { viewTypeSharedUI: viewTypeSharedUI, returnWindow: returnWindow, returnManuName: returnManuName },
            url: "/SharedUI/SelectAccountWindow",
            success: function (str) {
                $('#selectMemberWindow').html(str);
                $('#loading').hide();
            },
            error: function (jqXHR, textStatus, errorThrown) {
                alert("An error has occurred");
                $('#loading').hide();
            }
        });
    }
}

function closeSelectMemberWindow() {
    $('#selectMemberWindow').html("");
}

function closeSelectMemberWindowAfterCheck(returnWindow) {
    var chkHeight = $('#selectMemberWindow').height();
    var chkOpen = false;
    if (chkHeight != 0) {
        var useReturnName = $('#callReturnWindow').val();
        if (useReturnName == returnWindow) {
            closeSelectMemberWindow();//열려있는 창의 호출값 확인후 맞으면 닫기
        }
    }
}

//재사용 댓글관련 함수
function cancelComment(caller) {
    //alert(caller);
    $('#editIntID_' + caller).val(0);
    $('#editLongID_' + caller).val(0);
    $('#controlType_' + caller).val("add");
    $('#contorlComment_' + caller).val("");
    $('#contorlCommentSize_' + caller).text(0);
    $('#contorlCommentBtn_' + caller).text("ADD");
}

//댓글 길이 구하기
function checkCommentContentsSize(caller) {
    var maxByte = 300; //최대 입력 바이트 수
    var str = $('#contorlComment_' + caller).val();
    var str_len = str.length;

    var rbyte = 0;
    var rlen = 0;
    var str2 = "";

    for (var comi = 0; comi < str_len; comi++) {
        var oneChar = escape(str.charAt(comi));

        if (oneChar.length == 1) {
            rbyte++;
        } else if (oneChar.indexOf("%u") != -1) {
            rbyte += 2;
        } else if (oneChar.indexOf("%") != -1) {
            rbyte++;
        }

        if (rbyte <= maxByte) {
            rlen = comi + 1; //return할 문자열 갯수
        }
    }

    if (rbyte > maxByte) {
        alert("Maximum input value is 300 bytes!");
        str2 = str.substr(0, rlen); //문자열 자르기
        $('#contorlComment_' + caller).val(str2);
        checkCommentContentsSize(caller);
    } else {
        $('#contorlCommentSize_' + caller).text(rbyte);
    }
}

function sharedEditComment(caller, boardCommentID, idKey) {
    var comment = $('#' + idKey).val();
    $('#editLongID_' + caller).val(boardCommentID);
    $('#controlType_' + caller).val("edit");
    $('#contorlComment_' + caller).val(comment);
    $('#contorlCommentBtn_' + caller).text("Edit");
    checkCommentContentsSize(caller);
}

function sharedDelteComment(caller, boardCommentID) {
    if (confirm("Are you sure you want to delete this comment?")) {
        $('#editLongID_' + caller).val(boardCommentID);
        $('#controlType_' + caller).val("delete");
        $('#contorlCommentBtn_' + caller).click();
    }
}

//양식선택 창 열기/닫기 함수
function openSelectDocumentWindow(returnWindow, returnManuName) {
    var chkHeight = $('#selectDocumentWindow').height();//드래그 기능을 갖고 있으니 이름변경 불가

    var chkOpen = false;
    if (chkHeight == 0) {
        chkOpen = true;
    } else {
        var useReturnName = $('#callReturnDocumentWindow').val();
        if (useReturnName != returnWindow) {
            if (confirm("The form selection window is already called for another purpose.\n Are you sure you want to call the form selection window again?")) {
                chkOpen = true;
            } else {
                return false;
            }
        } else {
            alert("Form selection window is already open.");
            return false;
        }
    }

    if (chkOpen) {
        $('#loading').show();
        $.ajax({
            type: "GET",
            cache: false,
            data: { returnWindow: returnWindow, returnManuName: returnManuName },
            url: "/SharedUI/SelectDocumentWindow",
            success: function (str) {
                $('#selectDocumentWindow').html(str);
                $('#loading').hide();
            },
            error: function (jqXHR, textStatus, errorThrown) {
                alert("An error has occurred");
                $('#loading').hide();
            }
        });
    }
}

function closeSelectDocumentWindow() {
    $('#selectDocumentWindow').html("");
}

function closeSelectDocumentWindowAfterCheck(returnWindow) {
    var chkHeight = $('#selectDocumentWindow').height();
    var chkOpen = false;
    if (chkHeight != 0) {
        var useReturnName = $('#callReturnDocumentWindow').val();
        if (useReturnName == returnWindow) {
            closeSelectMemberWindow();//열려있는 창의 호출값 확인후 맞으면 닫기
        }
    }
}


//업로드된 파일뷰 재사용 함수
function sharedUIDeleteUploadFile(caller, intID, parentID, longID) {
    //alert(caller + "////" + id);
    if (confirm('Are you sure you want to delete the attached file?')) {
        $('#loading').show();
        $.ajax({
            type: "POST",
            cache: false,
            data: { caller: caller, intID: intID, longID: longID },
            url: "/SharedUI/DeleteAttachmentFile",
            success: function (str) {
                $('#loading').hide();
                if (str == "success") {
                    switch (caller) {
                        case "SurveyRead":
                            surveyManagerCallSurveyInfomationDetail(0);
                            //설문조사관리에서는 파일을 삭제하고, 본문에 첨부인 파일인경우 UI를 다시 로딩해야함
                            break;
                        default:
                            sharedUICallSharedUICommentList(caller, intID, parentID);
                            break;
                    }
                } else {
                    alert("An error has occurred");
                }
            },
            error: function (jqXHR, textStatus, errorThrown) {
                $('#loading').hide();
                alert("An error has occurred");
            }
        });
    }


}

function sharedUICallSharedUICommentList(caller, intID, longID) {
    var url = "";

    var updateTargetID = caller + "SharedUIUploadedFileList";
    switch (caller) {
        case "BoardGallary"://코드만 재사용 하였음
            url = "/Board/BoardAttachmentList";
            break;
        default:
            url = "/SharedUI/SharedUploadedFileList";
            break;
    }

    $('#loading').show();
    $.ajax({
        type: "GET",
        cache: false,
        data: { caller: caller, intID: intID, longID: longID },
        url: url,
        success: function (str) {
            $('#' + updateTargetID).html(str);
            $('#loading').hide();
        },
        error: function (jqXHR, textStatus, errorThrown) {
            $('#loading').hide();
            alert("An error has occurred");
        }
    });
}


//자료실 연동 재사용 함수
function callSharedUIReferenceRoomFileList(appName) {
    var referFileIDs = $('#referFileIDs_' + appName).val();
    var referAddFileIDs = $('#referAddFileIDs_' + appName).val();
    var isGallary = $('#referIsGallary_' + appName).val();
    var delFileID = $('#referDeleteFileID_' + appName).val();

    if (referAddFileIDs != "") {
        if (referFileIDs == "") {
            referFileIDs = referAddFileIDs;
        } else {
            referFileIDs = referFileIDs + "," + referAddFileIDs;
        }
    }
    $('#referAddFileIDs_' + appName).val("");
    $('#referDeleteFileID_' + appName).val("");

    var inIDs = [];
    $('input[name="shareUIInContentFile_' + appName + '"]:checked').each(function () {
        inIDs.push($(this).attr("value"));
    });

    $('#loading').show();
    $.ajax({
        type: "GET",
        cache: false,
        traditional: true,
        data: { appName: appName, isGallary: isGallary, referFileIDs: referFileIDs, delFileID: delFileID, includeContentIDs: inIDs },
        url: "/SharedUI/SharedUIReferenceRoomFileList",
        success: function (str) {
            $('#sharedUIReferenceRoomFileList_' + appName).html(str);
            $('#loading').hide();
        },
        error: function (jqXHR, textStatus, errorThrown) {
            $('#loading').hide();
            alert("An error has occurred");
        }
    });
}

function deleteSharedUIReferenceRoomFileList(appName, fileID) {
    $('#referDeleteFileID_' + appName).val(fileID);
    callSharedUIReferenceRoomFileList(appName);
}

function CopySharedUIReferenceRoomFileList(appName, docID) {
    var referFileIDs = $('#referFileIDs_' + appName).val();
    if (referFileIDs != "" && docID != null && docID != "") {
        var inIDs = [];
        $('input[name="shareUIInContentFile_' + appName + '"]:checked').each(function () {
            inIDs.push($(this).attr("value"));
        });

        $.ajax({
            type: "POST",
            cache: false,
            traditional: true,
            data: { appName: appName, docID: docID, referFileIDs: referFileIDs, includeContentIDs: inIDs },
            url: "/SharedUI/CopySharedUIReferenceRoomFileList",
            success: function (str) {
                if (str != "success") {
                    alert("An error has occurred");
                }
            },
            error: function (jqXHR, textStatus, errorThrown) {
                alert("An error has occurred");
            }
        });
    }
}

//이미지/동영상/전자결재문서 뷰어 함수
function CallSharedUIViewer(caller, id, longID) {
    //layOutView();

    //$('#loading').show();
    //$.ajax({
    //    type: "GET",
    //    cache: false,
    //    data: { caller: caller, id: id, longID: longID },
    //    url: "/SharedUI/SharedUIViewer",
    //    success: function (str) {
    //        $('#popUpLayer2').html(str);
    //        $('#loading').hide();
    //    },
    //    error: function (jqXHR, textStatus, errorThrown) {
    //        $('#loading').hide();
    //        alert("An error has occurred");
    //    }
    //});

    window.open("/SharedUI/SharedUIViewer?caller=" + caller + "&id=" + id + "&longID=" + longID);
}

//전자결재 창 갱신 함수
function refreshApprovalWindowInSiteJS() {
    var chk = 0;
    if ($('#approvalBoxListView').length > 0) {
        chk = 1;
    }

    if ($('#CheckExistApprovalDocumentList').length > 0) {
        chk = 2;
    }

    if (chk > 1) {
        $('#loading').show();
        $.ajax({
            type: "POST",
            cache: false,
            url: "/Approval/ApprovalBoxList",
            success: function (str) {
                $('#loading').hide();
                $('#approvalBoxListView').html(str);
                if (chk == 2) {
                    var boxType = $('#approvalBoxType').val();
                    if (boxType == "myBox") {

                        $('#loading').show();
                        $.ajax({
                            type: "POST",
                            cache: false,
                            data: { boxType: boxType, boxID: 0 },
                            url: "/Approval/ApprovalDocumentBox",
                            success: function (str) {
                                $('#loading').hide();
                                $('#approvalDocumentBoxView').html(str);
                            },
                            error: function (jqXHR, textStatus, errorThrown) {
                                alert("An error has occurred");
                                $('#loading').hide();
                            }
                        });
                    }

                }
            },
            error: function (jqXHR, textStatus, errorThrown) {
                alert("An error has occurred");
                $('#loading').hide();
            }
        });
    }

}


//다국어지원을 위한 언어변경 함수
function setLanguage() {
    var lang = $('#languageSet').val();
    $('#loading').show();
    $.ajax({
        type: "GET",
        cache: false,
        url: "/Main/ChangeLanguage",
        data: { language: lang },
        success: function (str) {
            if (str == "success") {
                window.location.reload(true);
            } else {
                alert("An error has occurred");
            }
            $('#loading').hide();
        },
        error: function (jqXHR, textStatus, errorThrown) {
            $('#loading').hide();
            alert("An error has occurred");
        }
    });

}

function numberWithCommas(x) {
    return x.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",");
}



function custom10DocCalculator() {
    //custom10DocAnalTbl

    var curIDs = $('#expSharedUICurrencyIDs').val();
    curIDs = eval("[" + curIDs + "]");
    var amos = $('#expSharedUIAmounts').val();
    amos = eval("[" + amos + "]");
    var curs = $('#expSharedUICurrencies').val();
    curs = curs.split(",");

    var expCurIDs = $('#custom10DocCurrencyIDs').val();
    expCurIDs = eval("[" + expCurIDs + "]");
    var expAmos = $('#custom10DocAmounts').val();
    expAmos = eval("[" + expAmos + "]");
    var expCurs = $('#custom10DocCurrencies').val();
    expCurs = expCurs.split(",");

    var curAllIDs = [];
    var curAlls = [];
    for (var i = 0; i < curIDs.length; i++) {
        var chk = false;
        for (var j = 0; j < curAllIDs.length; j++) {
            if (curIDs[i] == curAllIDs[j]) {
                chk = true;
            }
        }

        if (!chk) {
            curAllIDs.push(curIDs[i]);
            curAlls.push(curs[i]);
        }
    }

    for (var i = 0; i < expCurIDs.length; i++) {
        var chk = false;
        for (var j = 0; j < curAllIDs.length; j++) {
            if (expCurIDs[i] == curAllIDs[j]) {
                chk = true;
            }
        }

        if (!chk) {
            curAllIDs.push(expCurIDs[i]);
            curAlls.push(expCurs[i]);
        }
    }


    $('#custom10DocAnalTbl').html("");

    for (var i = 0; i < curAllIDs.length; i++) {

        var amount = 0;
        if (curIDs.length > 0 && curIDs != null) {
            for (var j = 0; j < curIDs.length; j++) {
                if (curAllIDs[i] == curIDs[j]) {
                    amount = amos[j];
                }
            }
        }

        var expAmount = 0;
        if (expCurIDs.length > 0 && expCurIDs != null) {
            for (var j = 0; j < expCurIDs.length; j++) {
                if (curAllIDs[i] == expCurIDs[j]) {
                    expAmount = expAmos[j];
                }
            }
        }

        var chkType = "-";
        var compareAmo = "-";
        var message = "";
        if (amount > expAmount) {
            chkType = "return";
            compareAmo = numberWithCommas(Math.round((amount - expAmount) * 100) / 100);
            message = "The total expense less than cash advances.  Balance amount will be returned and proof must be attached.";
        }

        var bankInfo = "";
        if (expAmount > amount) {
            chkType = "Additional approval";
            compareAmo = numberWithCommas(Math.round((amount - expAmount) * 100) / 100);
            message = "Upon approved, the additional amount will be considered as approved and the additional amount will be.";
            bankInfo = $('#expSharedUIBankInfo').val();
        }
        //-금액일때만 사용자의 계좌를 표시


        var tr = '<tr class="CustomTBodyTR tHover"><td>' + curAlls[i] + '</td><td class="bLeftC tRight">' + numberWithCommas(amount) + '</td ><td class="bLeftC tRight">' + numberWithCommas(expAmount) + '</td><td class="bLeftC">' + chkType + '</td><td class="bLeftC tRight">' + compareAmo + '</td><td class="bLeftC">' + bankInfo + '</td><td class="bLeftC">' + message + '</td></tr>';
        $('#custom10DocAnalTbl').append(tr);
    }



}
