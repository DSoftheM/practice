import debounce from "lodash.debounce"
import {} from "lodash"
import {} from "axios"

const debounced = debounce(addButtons, 300)

const observer = new MutationObserver((mutations) => {
  mutations.forEach((mutation) => {
    mutation.addedNodes.forEach((node) => {
      if (node instanceof HTMLVideoElement) {
        console.log(`Found new video: ${node.src}`)
      }
    })
  })
})

// function debounce<F extends (...args: any[]) => void>(func: F, waitFor: number) {
//   let timeout: number | undefined

//   return (...args: Parameters<F>) => {
//     if (timeout) {
//       clearTimeout(timeout)
//     }
//     timeout = setTimeout(() => {
//       func(...args)
//     }, waitFor)
//   }
// }

observer.observe(document.body, { childList: true, subtree: true })

function addButtons() {
  const videos = document.querySelectorAll("video")
  console.log(`Found ${videos.length} videos`)

  videos.forEach((video, index) => {
    const src = video.src || video.querySelector("source")?.src
    if (!src) {
      console.warn(`Video ${index + 1} has no source`)
      return
    }
    video.parentElement?.appendChild(createButton(src))
  })
}

function createButton(src: string) {
  const button = document.createElement("button")
  button.innerText = `Download Video`
  button.addEventListener("click", () => {
    console.log(`Downloading video from ${src}`)
  })
  return button
}
