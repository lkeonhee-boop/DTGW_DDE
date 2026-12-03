CKEDITOR.editorConfig = function (config) {
    //config.font_names = '맑은 고딕;굴림;돋움;바탕;궁서;나눔손글씨 붓/Nanum Brush Script;나눔손글씨 펜/Nanum Pen Script;제주한라산/Jeju Hallasan;노토산스 한글/Noto Sans KR;Paytone One;Work Sans;Akronim;Allura;Macondo;Indie Flower;Dancing Script;' + CKEDITOR.config.font_names;
    //config.font_defaultLabel = 'NanumGothic'; // 기본 폰트 지정
    //config.font_names = 'NanumGothic/NanumGothic;Malgun Gothic/Malgun Gothic;Arial/Arial,Gulim/Gulim'; // 폰트 목록
    config.fontSize_defaultLabel = '12'; // 기본 폰트 크기 지정
    //config.fontSize_sizes = '12/12px;14/14px;16/16px;'; // 폰트 크기
    config.resize_enabled = false; // 에디터 크기 조절 사용여부
    config.enterMode = CKEDITOR.ENTER_BR; // 엔터시 <br> 
    config.startupFocus = false; // 글쓰기 시작시 포커스 사용여부
    config.toolbarCanCollapse = false; // 툴바 클릭시 접히는 여부
    config.menu_subMenuDelay = 0; // 메뉴 클릭 할 때 딜레이 값

    //config.toolbarGroups =
    //    [
    //        { name: 'clipboard', groups: ['undo', 'clipboard'] },
    //        { name: 'editing', groups: ['find', 'selection'] },
    //        { name: 'links' },
    //        { name: 'insert' },
    //        { name: 'tools' },
    //        { name: 'document', groups: ['mode'] },
    //        { name: 'basicstyles', groups: ['basicstyles', 'cleanup'] },
    //        { name: 'paragraph', groups: ['list', 'indent', 'blocks', 'align', 'bidi'] },
    //        { name: 'styles' },

    //    ];

    // 노출 툴바 세팅
    config.toolbarGroups = [
        { name: 'document', groups: ['document', 'doctools', 'mode'] },
        { name: 'clipboard', groups: ['clipboard', 'undo'] },
        { name: 'editing', groups: ['find', 'selection', 'editing'] },
        { name: 'forms', groups: ['forms'] },
        { name: 'basicstyles', groups: ['basicstyles', 'cleanup'] },
        { name: 'paragraph', groups: ['list', 'indent', 'blocks', 'align', 'bidi', 'paragraph'] },
        { name: 'links', groups: ['links'] },
        { name: 'insert', groups: ['insert'] },
        { name: 'styles', groups: ['styles', 'Font', 'FontSize'] },
        { name: 'fonts', groups: ['fonts'] },
        { name: 'colors', groups: ['colors'] },
        { name: 'others', groups: ['others'] },
        { name: 'about', groups: ['about'] },
        { name: 'tools', groups: ['tools'] }
    ];

    // 버튼 숨기기 세팅
    //config.removeButtons = 'Save,Templates,NewPage,Preview,Print,PasteFromWord,PasteText,SelectAll,Scayt,Form,Checkbox,Radio,TextField,Textarea,Select,Button,ImageButton,HiddenField,Superscript,Subscript,CopyFormatting,CreateDiv,Blockquote,Cut,Copy,Paste,Redo,Undo,Find,Replace,BidiLtr,BidiRtl,Language,Anchor,Flash,HorizontalRule,Smiley,SpecialChar,PageBreak,Iframe,ShowBlocks,About,Indent,Outdent,JustifyLeft,JustifyCenter,JustifyRight,JustifyBlock,Unlink,Styles,Format';

    config.removeButtons = 'Save,Templates,NewPage,Preview,PasteFromWord,PasteText,SelectAll,Scayt,Form,Checkbox,Radio,TextField,Textarea,Select,Button,ImageButton,HiddenField,Superscript,Subscript,CopyFormatting,CreateDiv,Blockquote,Cut,Copy,Paste,Redo,Undo,Find,Replace,BidiLtr,BidiRtl,Language,Anchor,Flash,HorizontalRule,Smiley,SpecialChar,PageBreak,ShowBlocks,About,Indent,Outdent,JustifyBlock,Unlink,Styles,Format';

    // 업로드 자세히 탭 숨기기
    config.removeDialogTabs = 'image:advanced;link:advanced';


    // 업로드
    //config.filebrowserUploadUrl = '/Editor/Upload';
    //config.filebrowserImageUploadUrl = '/Editor/Upload';
};
