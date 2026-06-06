define([],function(){
var o = {};"use strict";var t={};var d={REACTION_COMPONENTS:"widgets",ICON_REACTIONS:"icons"};function l(e,c,r){var i=t[e]||{};var n=i[c]||[];if(n.indexOf(r)===-1){n.push(r);i[c]=n;t[e]=i}}function s(e,c,r){if(!t[e]){return}var i=t[e];if(!i[c]){return}var n=i[c];var a=n.indexOf(r);if(a!==-1){n.splice(a,1)}}function v(e){return t[e]}var f={collections:d,add:l,remove:s,get:v};o.LinkedHooksStore=f;o.add=l;o.collections=d;o.get=v;o.remove=s
return o;
});
//# sourceMappingURL=LinkedHooksStore_dfsh01e3.js.map
