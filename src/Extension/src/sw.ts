import { Message } from "./message"

console.log("tweb sw has started")

chrome.runtime.onMessage.addListener((message: Message, sender, sendResponse) => {
  console.log(message)

  if (message.type === "DOWNLOAD") {
    const { src, type } = message.mediaInfo
    console.log(`Received download request for ${type} from ${src}`)
  }
})
