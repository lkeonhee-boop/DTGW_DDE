
; (function (global, factory) {
    typeof exports === 'object' && typeof module !== 'undefined'
        && typeof require === 'function' ? factory(require('../moment')) :
        typeof define === 'function' && define.amd ? define(['../moment'], factory) :
            factory(global.moment)
}(this, (function (moment) {
    'use strict';


    var ko = moment.defineLocale('ko', {
        months: '1月_2月_3月_4月_5月_6月_7月_8月_9月_10月_11月_12月'.split('_'),
        monthsShort: '1月_2月_3月_4月_5月_6月_7月_8月_9月_10月_11月_12月'.split('_'),
        weekdays: '日曜日_月曜日_火曜日_水曜日_木曜日_金曜日_土曜日'.split('_'),
        weekdaysShort: '日_月_火_水_木_金_土'.split('_'),
        weekdaysMin: '日_月_火_水_木_金_土'.split('_'),
        longDateFormat: {
            LT: 'Ah時m分',
            LTS: 'Ah時m分s秒',
            L: 'YYYY.MM.DD',
            LL: 'YYYY年M月D日',
            LLL: 'YYYY年M月D日Ah時m分',
            LLLL: 'YYYY年M月D日Ah時m分 dddd',
            l: 'YYYY.MM.DD',
            ll: 'YYYY MMMM D',
            lll: 'YYYY MMMM D A h:mm',
            llll: 'YYYY MMMM D dddd A h:mm'
        },
        calendar: {
            sameDay: '今日 LT',
            nextDay: '明日 LT',
            nextWeek: '来週 dddd LT',
            lastDay: '昨日 at LT',
            lastWeek: '前週 dddd LT',
            sameElse: 'L'
        },
        relativeTime: {
            future: '%s後',
            past: '%s前',
            s: '数秒',
            ss: '%d 秒',
            m: '1分',
            mm: '%d 分',
            h: '1時間',
            hh: '%d 時間',
            d: '1日',
            dd: '%d日',
            M: '1ヶ月',
            MM: '%dヶ月',
            y: '1年',
            yy: '%d年'
        },
        dayOfMonthOrdinalParse: /\d{1,2}日/,
        ordinal: function (a, b) { switch (b) { case "d": case "D": case "DDD": return a + "日"; default: return a } },
        meridiemParse: /午前|午後/i,
        isPM: function (a) { return "午後" === a },
        meridiem: function (hour, minute, isUpper) {
            return hour < 12 ? '午前' : '午後';
        }
    });

    return ko;

})));
