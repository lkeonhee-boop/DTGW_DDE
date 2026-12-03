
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
        weekdays: '星期日_星期一_星期二_星期三_星期四_星期五_星期六'.split('_'),
        weekdaysShort: '周日_周一_周二_周三_周四_周五_周六'.split('_'),
        weekdaysMin: '日_一_二_三_四_五_六'.split('_'),
        longDateFormat: {
            LT: 'Ah点mm分',
            LTS: 'Ah点m分s秒',
            L: 'YYYY.MM.DD',
            LL: 'YYYY年MMMD日',
            LLL: 'YYYY年MMMD日Ah点mm分',
            LLLL: 'YYYY年MMMD日ddddAh点mm分',
            l: 'YYYY.MM.DD',
            ll: 'YYYY MMMM D',
            lll: 'YYYY MMMM D A h:mm',
            llll: 'YYYY MMMM D dddd A h:mm'
        },
        calendar: {
            sameDay: function () { return 0 === this.minutes() ? "今天Ah点整" : "今天LT" },
            nextDay: function () { return 0 === this.minutes() ? "明天Ah点整" : "明天LT" },
            nextWeek: function () { var a, c; return a = b().startOf("week"), c = this.diff(a, "days") >= 7 ? "下" : "本", 0 === this.minutes() ? c + "dddAh点整" : c + "dddAh点mm" },
            lastDay: function () { return 0 === this.minutes() ? "昨天Ah点整" : "昨天LT" },
            lastWeek: function () { var a, c; return a = b().startOf("week"), c = this.unix() < a.unix() ? "上" : "本", 0 === this.minutes() ? c + "dddAh点整" : c + "dddAh点mm" },
            sameElse: "LL",
            sameElse: 'L'
        },
        relativeTime: {
            future: '%s内',
            past: '%s前',
            s: '几秒',
            ss: '%d 秒',
            m: '1 分钟',
            mm: '%d 分钟',
            h: '1 小时',
            hh: '%d 小时',
            d: '1 天',
            dd: '%d 天',
            M: '1 个月',
            MM: '%d 个月',
            y: '1年',
            yy: '%d年'
        },
        dayOfMonthOrdinalParse: /\d{1,2}(日|月|周)/,
        ordinal: function (a, b) { switch (b) { case "d": case "D": case "DDD": return a + "日"; case "M": return a + "月"; case "w": case "W": return a + "周"; default: return a } },
        meridiemParse: /凌晨|早上|上午|中午|下午|晚上/,
        meridiem: function (a, b, c) { var d = 100 * a + b; return 600 > d ? "凌晨" : 900 > d ? "早上" : 1130 > d ? "上午" : 1230 > d ? "中午" : 1800 > d ? "下午" : "晚上" }
    });

    return ko;

})));
