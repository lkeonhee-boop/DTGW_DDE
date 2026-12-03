
function layOutView() {
    var height = document.getElementsByTagName("HTML")[0].scrollHeight;
    $('#all_body').css("display", "block");
    $('#all_body').css("height", height);
}

function layerCloseMain() {
    $('#popUpLayer1').html("");
    $('#popUpLayer1').css("height", "0px");
    $('#all_body').css("display", "none");
    $('#all_body').css("z-index", 1000001);
}

function resize() {
    var heights = window.innerHeight;
    $('#all_body').css("height", heights);
}

resize();
window.onresize = function () {
    resize();
};


//다국어지원을 위한 언어변경 함수
function setLanguage() {
    var lang = $('input[name="windowSwitch"]:checked').val();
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

//이미지/동영상/전자결재문서 뷰어 함수
function CallSharedUIViewer(caller, id, longID) {
    layOutView();

    $('#loading').show();
    $.ajax({
        type: "GET",
        cache: false,
        data: { caller: caller, id: id, longID: longID },
        url: "/SharedUI/SharedUIViewer",
        success: function (str) {
            $('#popUpLayer1').html(str);
            $('#popUpLayer1').css("height", "95%");
            $('#loading').hide();
        },
        error: function (jqXHR, textStatus, errorThrown) {
            $('#loading').hide();
            alert("An error has occurred");
        }
    });
}