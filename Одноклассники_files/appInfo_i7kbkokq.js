define([],function(){
var n = {};"use strict";var i=function(p){p["IOS"]="ios";p["IPHONE"]="iphone";p["ANDROID"]="android";p["NO_APP"]="noapp";return p}(i||{});var o="noapp";var e="0.0.0";function t(){if(document.body.dataset.appClient){return document.body.dataset.appClient}return o}function r(){if(document.body.dataset.appVersion){return document.body.dataset.appVersion}return e}function d(){return t()!=="noapp"}function a(){return t()!=="ios"}function u(){return t()!=="android"}n.Client=i;n.getAppClient=t;n.getAppVersion=r;n.isAndroidApp=u;n.isIosApp=a;n.isOdklApp=d
return n;
});
//# sourceMappingURL=appInfo_i7kbkokq.js.map
