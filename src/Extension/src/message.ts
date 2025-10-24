export type DownloadMessage = {
  type: "DOWNLOAD"
  mediaInfo: {
    src: string
    type: "video" | "audio"
  }
}

export type BlobReadyMessage = {
  type: "BLOB_READY"
  blobData: string
  originalType: "video" | "audio"
}

export type FetchBlobMessage = {
  type: "FETCH_BLOB"
  src: string
  mediaType: "video" | "audio"
}

export type Message = DownloadMessage | BlobReadyMessage | FetchBlobMessage
