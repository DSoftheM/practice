import { Message } from "./message"

console.log("tweb sw has started")

chrome.runtime.onMessage.addListener((message: Message, sender, sendResponse) => {
  console.log(message)

  if (message.type === "BLOB_READY") {
    chrome.downloads.download({
      url: message.blobData,
      filename: `downloaded_media.${message.originalType === "video" ? "mp4" : "mp3"}`,
    })
  }

  if (message.type === "DOWNLOAD") {
    const { src, type } = message.mediaInfo
    console.log(`Received download request for ${type} from ${src}`)

    // if not authorized
    // if (true) {
    //   chrome.notifications.create("auth-cta", {
    //     type: "basic",
    //     iconUrl: "/icons/icon48.png",
    //     title: "You aren't authorized yet!",
    //     message: "Please authorize the extension to enable downloads.",
    //     priority: 2,
    //     buttons: [{ title: "Log in" }],
    //   })
    //   return
    // }

    fetch(src, {
      headers: { Range: "bytes=0-" },
      credentials: "include",
    })
  }
})

chrome.notifications.onButtonClicked.addListener((notificationId, buttonIndex) => {
  if (notificationId == "auth-cta" && buttonIndex == 0) {
    chrome.tabs.create({ url: `chrome-extension://${chrome.runtime.id}/src/options.html` })
  }
})
