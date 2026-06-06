define(["OK/utils/dom"],function(t){
var a = {};"use strict";function n(s){t.firstByClass(s,"comments_text").classList.remove("__reveal-2","__reveal-3");t.firstByClass(s,"comments_text_more").classList.add("invisible");var e=t.firstByClass(s,"comments_text");var i=t.firstByClass(e,"js-text-preview");var r=t.firstByClass(e,"js-text-full");if(r&&i){i.classList.add("invisible");r.classList.remove("invisible")}}function l(s){var e=t.firstByClass(s,"comments_text");if(!e){return}var i=parseInt(e.getAttribute("data-max-lines"),10);if(isNaN(i)){return}var r=s.querySelector(".reveal-control, .comments_text_more"),c=parseInt(window.getComputedStyle(e)["line-height"],10)||21,o=e.firstChild.clientHeight/c;var f=o>i+1;if(f){r.classList.remove("invisible")}else{e.classList.remove("__reveal-2","__reveal-3")}}var v={expand:n,activate:l};a.activate=l;a.default=v;a.expand=n;Object.defineProperty(a,"__esModule",{value:true})
return a;
});
//# sourceMappingURL=Reveal_czcdpepw.js.map
