import {onBeforeUnmount,onMounted,type Ref} from 'vue'

export function useDismissiblePopover(root:Ref<HTMLElement|null>,open:Ref<boolean>,close:()=>void=()=>{open.value=false}){
  function onPointerDown(event:PointerEvent){if(open.value&&root.value&&!root.value.contains(event.target as Node))close()}
  function onKeyDown(event:KeyboardEvent){if(open.value&&event.key==='Escape')close()}
  onMounted(()=>{document.addEventListener('pointerdown',onPointerDown);document.addEventListener('keydown',onKeyDown)})
  onBeforeUnmount(()=>{document.removeEventListener('pointerdown',onPointerDown);document.removeEventListener('keydown',onKeyDown)})
}
