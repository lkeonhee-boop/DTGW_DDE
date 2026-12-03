$.fn.extend({
    shareFileUploader: function (opt) {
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
        var url = opt === undefined || opt.url === undefined ? '/ReferenceRoom/FileUpload' : opt.url;
        var width = opt === undefined || opt.url === undefined ? '100%' : opt.width;

        $inputFile.hide();
        var fileTagId = $(this).attr('id');
        this.after($('<div class="FileUploadGrid clearfix"><div id="upload-file-message"/></div>'));
        var $info = $inputFile.next();
        var $message = $('#upload-file-message');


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
            $('#shareFileTotalByte').text("Now " + totalByteSize);
            files.splice(ns, 1);

            if (files.length == 0) {
                totalByte = 0;
                var totalByteSize = bytesToSize(totalByte);
                $('#shareFileTotalByte').text("Now " + totalByteSize);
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
            $('#shareFileTotalByte').text("Now " + totalByteSize);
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
                $('#shareFileTotalByte').text("Now " + totalByteSize);

                var reader = new FileReader();
                reader.onload = function (e) {
                    var size = bytesToSize(file.size);

                    if (file.type.match("image.*")) {

                        tag = "<div class='AttachDiv' id='uploadShareFileWrap_" + indexI + "_" + idName + "' data-file-name='" + file.name + "' data-file='" + files.length + "'><table><tbody><tr><td rowspan='2' scope='col' width='53px' class='tLeft AttachDivImg'><img src=\"" + e.target.result + "\" /></td><td scope='col' width='*' class='tLeft tdEllipsis tBottom'>" + file.name + "</td><td rowspan='2' scope='col' width='30px'><button type='button' value='uploadShareFileWrap_" + indexI + "_" + idName + "' fileSize='" + file.size + "' class='AttachBtn'><i class='glyphicon glyphicon-remove'></i></button></td></tr><tr><td class='tLeft tdEllipsis tTop'><span class='AttachDateC'>" + size + "</span></td></tr></tbody></table></div>"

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

                        tag = "<div class='AttachDiv' id='uploadShareFileWrap_" + indexI + "_" + idName + "' data-file-name='" + file.name + "' data-file='" + files.length + "'><table><tbody><tr><td rowspan='2' scope='col' width='53px' class='tLeft AttachDivImg'><img src='/Content/Images/board/" + fileImg + "' /></td><td scope='col' width='*' class='tLeft tdEllipsis tBottom'>" + file.name + "</td><td rowspan='2' scope='col' width='30px'><button type='button' value='uploadShareFileWrap_" + indexI + "_" + idName + "' fileSize='" + file.size + "' class='AttachBtn'><i class='glyphicon glyphicon-remove'></i></button></td></tr><tr><td class='tLeft tdEllipsis tTop'><span class='AttachDateC'>" + size + "</span></td></tr></tbody></table></div>"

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

                $.each(files, function (idx, val) {
                    _data.append('postFile', val);
                });

                $('#loading').show();
                $.ajax({
                    type: "POST",
                    url: url,
                    contentType: false,
                    processData: false,
                    data: _data
                    //async: false
                }).done(function (result) {
                    $('#loading').hide();
                    if (callbackFunc !== undefined)
                        window[callbackFunc]();
                    files = []; $info.empty();
                }).fail(function (xhr) {
                    $('#loading').hide();
                    alert("An error occurred during file transfer!");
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