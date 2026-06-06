define(["OK/cookie"],function(o){
var i = {};"use strict";var d="_okSat";var t="dme";var r=window.navigator;var e=r.userAgent.toLowerCase();var f=r.platform?r.platform.toLowerCase():"";var v=o.readCookie(d)!==null;var l=o.readCookie(t)==="true"||document.getElementById("__gwtd__m")!==null;var n=e.indexOf("chrome")>-1;var a=!n&&(e.indexOf("webkit")>-1||e.indexOf("khtml")>-1);var s=a&&e.indexOf("android")>-1;var u=a&&e.indexOf("iphone")>-1;var O=a&&(e.indexOf("ipad")>-1||f.indexOf("ipad")>-1);var m=!a&&!n&&e.indexOf("gecko")>-1;var E=u||O||s;i.SELENIUM_COOKIE_NAME=d;i.isDebug=l;i.isGecko=m;i.isSeleniumMode=v;i.isTouchableMobile=E
return i;
});
//# sourceMappingURL=environment_n9tcq4ka.js.map
