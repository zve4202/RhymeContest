define([],function(){
var f = {};"use strict";function r(n,t){if(!(n instanceof t)){throw new TypeError("Cannot call a class as a function")}}function i(n,t){for(var e=0;e<t.length;e++){var a=t[e];a.enumerable=a.enumerable||false;a.configurable=true;if("value"in a)a.writable=true;Object.defineProperty(n,a.key,a)}}function l(n,t,e){if(t)i(n.prototype,t);if(e)i(n,e);return n}var o=function(){function n(t){r(this,n);if(t){var e=t.split("&&&%%%");this.json=OK.util.parseJSON(e[0]);this.action=this.json.action;if(e.length===2){this.html=e[1]}}}l(n,[{key:"performRedirect",value:function t(){var e;if((e=this.json)==null?void 0:e.redirect){var a=decodeURIComponent(this.json.redirect).replace(/&amp;/g,"&");if(n.isExternalUrl(a)){window.open(a,"_blank")}else{window.navigateOnUrlFromJS(a)}}}}],[{key:"isExternalUrl",value:function t(e){return e.indexOf("http://")===0||e.indexOf("https://")===0}}]);return n}();f.ContentData=o
return f;
});
//# sourceMappingURL=ContentData_kv3p869b.js.map
