define([],function(){
var t = {};"use strict";function o(c){var e=document.createElement("textarea");e.value=c;document.body.appendChild(e);e.focus();e.select();if(document.execCommand("copy")){document.body.removeChild(e);return true}else{document.body.removeChild(e);return false}}t.copyText=o
return t;
});
//# sourceMappingURL=copyText_lq5sqk3e.js.map
