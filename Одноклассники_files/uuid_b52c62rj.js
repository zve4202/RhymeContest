define([],function(){
var i = {};"use strict";var a="0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz".split("");function u(){var n=new Array(36),r=0,t,e;for(e=0;e<36;e++){if(e===8||e===13||e===18||e===23){n[e]="-"}else if(e===14){n[e]="4"}else{if(r<=2){r=33554432+Math.random()*16777216|0}t=r&15;r=r>>4;n[e]=a[e===19?t&3|8:t]}}return n.join("")}var f={generate:u};i.default=f;i.generate=u;Object.defineProperty(i,"__esModule",{value:true})
return i;
});
//# sourceMappingURL=uuid_b52c62rj.js.map
