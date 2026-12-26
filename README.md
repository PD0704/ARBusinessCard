# AR Business Card

XR · In progress

Scan a business card or its QR code and an AR profile appears on it.

## What it does
- Recognises a printed business card as an AR image target
- Reads the QR code on the card
- Shows the profile on the card, with action buttons for LinkedIn, portfolio, resume and save contact

## Built with
- Unity 2022.3 LTS
- AR Foundation 5.2.2 and ARCore XR Plugin 5.2.2
- ZXing.Net for QR code scanning
- Android (ARM64, min API 29), tested on Samsung Galaxy S24 Ultra

## v1 scope
In v1: card image target, QR scan, profile loaded from a JSON file, and the four action buttons. Save contact uses a vCard.

Not in v1: Firebase, accounts, Vuforia, and generating or sharing a card image.

## Run it
1. Clone the repo and open it in Unity 2022.3 LTS
2. Check Package Manager has AR Foundation 5.2.2 and ARCore XR Plugin 5.2.2
3. Edit the profile in `Assets/StreamingAssets/profile.json` (added in task 2.1)
4. Build for Android (ARM64) and install on an ARCore phone

## Links
[Portfolio](https://prahelika-portfolio.onrender.com) · [GitHub](https://github.com/PD0704/ARBusinessCard)

Prahelika Dutta
