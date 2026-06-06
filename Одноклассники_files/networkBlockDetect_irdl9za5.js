define([],function(){
var n = {};"use strict";var e,u;function r(){return new Promise(function(t){function i(){t(true)}window.mailruEnabled=function(){t(false)};e=document.createElement("script");e.type="text/javascript";e.src="//ad.mail.ru/adq/?callback=mailruEnabled&"+Date.now();e.onerror=i;document.head.appendChild(e);u=setTimeout(i,4e3)}).then(function(t){document.head.removeChild(e);window.mailruEnabled=null;e=null;clearTimeout(u);return t})}n.default=r;Object.defineProperty(n,"__esModule",{value:true})
return n;
});
//# sourceMappingURL=networkBlockDetect_irdl9za5.js.map
