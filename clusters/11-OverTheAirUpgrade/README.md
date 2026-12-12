# ZCL 11-OverTheAirUpgrade

ZCL chapter 11: upgrading the firmware (or other files: security credentials, configuration, logs,
pictures) of a device over the air. The client is the device being upgraded and pulls the image block by
block; the server holds the images and only answers, except for Image Notify. The image is an OTA upgrade
file (11.4): a header followed by tagged sub-elements; its authenticity comes from a signature sub-element
or, without signature, from the link key protecting the transfer (11.3.2).

Clusters: `OtaUpgrade`
