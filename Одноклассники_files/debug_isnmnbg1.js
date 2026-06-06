define([],function(){
var o = {};"use strict";function g(e,t){var b=t||{};var i=e.nodeName.toLowerCase();if(e.nodeType===1){var s=e.getAttributeNames();var n=[];var f;var h;for(var l=0,d=s.length;l<d;l++){var r=s[l];var u=e.getAttribute(r);if(r==="class"){h=u}else if(r==="id"){f=u}else{n.push(r+'="'+e.getAttribute(r)+'"')}}if(h){n.unshift('class="'.concat(h,'"'))}if(f){n.unshift('id="'.concat(f,'"'))}if(n.length){i+=" "+n.join(" ")}if(b.children&&e.hasChildNodes()){var v=e.children.length?e.children:e.childNodes;i+="\nchildren:\n";for(var c=0,p=v.length;c<p;c++){i+="    "+g(v[c],{children:false})+"\n"}}}else{i+="("+e.nodeType+")"}return i}o.getNodeDebugInfo=g
return o;
});
//# sourceMappingURL=debug_isnmnbg1.js.map
