# SansaWorkSpace 作業記録

更新日: 2027-01-02 (JST)
対象: mayusaki3/SansaWorkSpace / develop
管理区分: 作業状態の正本（正式な製品仕様書ではない）

## 現在工程

- 要件定義。タブレットの機能モデルと音声拡張・トランシーバー通信モデルまで確定。運営用途とワールドギミック版・アバターギミック版の要求、および両版の連携方針まで確定。タブレット間コピー＆ペーストの対象範囲・対応データ形式方針・転送許可方式を確定。プロジェクターの投影対象の割り当て方式・利用競合時の扱いを確定。他者へのPC操作権限の付与範囲・同時入力の段階的対応方針・初版の入力占有の取得／解除方針を確定。タブレット自体の利用・空間操作権限および同一ウィンドウの複数タブレット割り当て方針を確定。映像配信品質の設定方針およびPCアプリケーションの音声共有範囲・公開初期状態の基本方針を確定。初版の機能範囲（B案）と利用環境・公開側／利用側の役割境界を確定。アバターギミック版を先行する開発優先順位および既存ワールドでの他者への画面共有を最優先とする技術検証順序（B案）を確定。画面共有は静止画、連続画像、リアルタイム映像の順に段階的に検証する方針（C案）を確定。静止画共有に先立ち単純な表示変更・他者同期から段階的に確認する方式（B案）も確定。AV-01の検証方式（C案）と合格基準を確定。AV-01-E01は新規検証専用アバタープロジェクトを使用する（B案採用）。AV-01-E01およびAV-01-E02は利用者提出のスクリーンショットにより準備確認PASS。
- main / develop の存在を確認済み。develop のルートに README.md、README_en-US.md、LICENSE が存在する。公開用README（日英）を現時点の構想と開発状況に基づいて整備済み。PR #1（merge commit: 5b38ac4a27fad1f8e3f249afd867eab876478239）で main にマージ済み。利用者による確認後、要件定義を再開した。
- HLDocS の公開 main（目次に掲載された版: v0.6.1-preview）を参照する。
- プログラム、要件定義書、設計書、テスト仕様書は未作成。技術検証も未実施。

## 確定事項

- 目的: PC作業の様子をXR空間でも共有し、もくもく会などの共同作業を変革する。
- プロジェクト名: SansaWorkSpace。
- 公開GitHubリポジトリ、main / develop、作業は develop を対象とする。
- PC連携システムをXRプラットフォームから独立させる。初期対応はWindows、VRChat＋SteamVR。将来SansaXR等へ展開する。
- 利用者を大きく公開側（自身のPC作業等を公開する側）と利用側（公開された内容を利用する側）に区分する。公開側はギミックの導入およびPCアプリのインストールを必須とする。ただし、ワールドに対応ギミックが導入済みの場合、公開側自身のギミック導入は不要で、PCアプリのインストールのみを要求する。利用側には追加ギミック・PCアプリの導入等の特別な対応を要求しないことを目標要件とする。各形態での実現性は未検証。公開側・利用側は固定的な利用者区分ではなく、PC連携の有無による役割とする。他者の公開タブレットの閲覧、許可された操作、連携済みPCのタブレット間コピー＆ペーストを行うだけの利用側には追加導入を要求しない。自身のPCへのコピー＆ペーストや自身のPCウィンドウの公開など、自身のPCと連携する場合はPCアプリを必要とする。自身のPC連携を行う場合と他者の公開内容を利用する場合は両立可能とする。
- 初版の機能範囲はB案とし、複数タブレット、PCウィンドウ表示・操作、タブレット間コピー＆ペースト、他者への作業画面共有・操作権限付与、プロジェクター、PCアプリケーション音声共有を対象とする。仮想ペン・3Dマウス・ゲームパッド、拡声器・トランシーバー、運営用拡張機能は段階的に追加する。拡張を妨げない基本設計を目指す。技術検証結果により初版の実現手段・範囲を再検討する必要が生じた場合は利用者の判断を得る。
- PCの複数ウィンドウを独立した映像ストリームとして扱う。
- 本人の操作系と他者への共有系を分離する。
- タブレットは独立した汎用表示・操作装置とし、PCウィンドウを動的に割り当てる。VRChatではワールドオブジェクトとして扱う。
- 同一PCウィンドウを複数のタブレットへ割り当て可能とする（B案採用）。映像ストリームの共通利用を基本とし、各タブレットの位置・姿勢・物理サイズは独立して管理する。閲覧・操作権限および入力占有は既定の方針に従い、割り当てによって権限を拡大しない。具体的な映像配信・再利用方式は技術検証対象とする。
- タブレット間のコピー＆ペーストを必須要件とする。同一PC内では通常のクリップボードを利用し、異なるPC間でも利用者の明示的な許可に基づく転送に対応する（C案採用）。画面の公開設定とクリップボードの共有許可は独立させる。
- コピー＆ペーストの対応形式は拡張可能とする（C案採用）。同一PC内はWindows側に処理を委ね、SansaWorkSpace独自の形式制限を設けない。異なるPC間ではテキスト、画像、HTML・リッチテキスト、ファイル・フォルダを対応目標とし、アプリ固有形式は技術的に成立する場合に対応する。独自形式への変換を必須とせず、初版で全形式の対応を要求しない。
- 異なるPC間のコピー＆ペーストは、転送ごとの許可と利用者間の継続許可の両方式に対応する（C案採用）。今回のみ許可・セッション中の許可・拒否を想定する。PCのクリップボード全体を常時同期せず、利用者が明示的に共有操作したデータのみを転送する。画面閲覧権限およびPC操作権限とは独立する。許可の方向・失効処理などの詳細は設計時に検討する。
- プロジェクターを用意し、タブレットから投影を指示できることを必須要件とする。
- プロジェクターはタブレットに紐付け、タブレットへのPCウィンドウ割り当て変更に追従する（A案採用）。タブレットの移動・回転・物理サイズ変更、ローカル管理メニュー、別タブレットの操作は投影内容に影響しない。非公開ウィンドウを公開許可なしに投影してはならない。資料検索や運営操作はサブメニューや別タブレットの併用で行える構成とする。内部的な映像ストリーム参照方式は設計対象とする。
- 同一プロジェクターの利用競合時は、原則として現在の利用者が投影を終了するまで切り替えない。管理権限を持つ利用者は強制切り替え・投影終了を指示できる（C案採用）。プロジェクター管理権限とPCウィンドウの公開権限は独立し、管理者も公開許可のない内容を投影できない。
- タブレットからウィンドウを操作する行為をVR空間で共有する。
- 入力デバイスを独立したオブジェクトとし、特定タブレットに固定しない。仮想ペン（マウス代替を含む）、対応アプリで使用する3Dマウス等を想定する。
- 入力デバイスの機能適合性と編集・操作権限は別概念とする。
- 操作情報をWindows側に伝え、入力の解釈とアプリへの伝達をWindows・ドライバーに委ねる。入力デバイス追加時も同様とする。アプリごとの独自変換を原則設けない。
- タブレットへのPC入力操作時に対応ウィンドウをアクティブ化する。把持・移動・投影等の空間操作と区別する。
- タブレットのVR空間内の物理サイズとPCウィンドウのサイズを独立した操作で変更できるようにする（C案採用）。
- 映像配信品質は通信状況・処理負荷に応じた自動調整を基本とし、利用者による手動設定にも対応する（C案採用）。Windows上のウィンドウ解像度、映像配信解像度、タブレットの物理サイズを独立して扱う。具体的な解像度・フレームレート等の上限、制御方式、品質の実現性は技術検証後に判断する。
- 表示共有の公開設定はPCウィンドウ単位とする（C案採用）。タブレットの割り当て変更時に旧ウィンドウの公開設定を新ウィンドウへ引き継がない。閲覧権限と編集・操作権限は独立して管理する。

- PCウィンドウの情報公開レベルは非公開・内容公開の2段階（A案採用）。
- 新規割り当て時の映像・音声は非公開を基本とし、利用者が明示的に登録したアプリケーション別公開設定を適用可能とする（C案採用）。映像・音声を独立して設定し、未登録アプリは非公開とする。旧ウィンドウの公開設定を新ウィンドウに引き継がず、関連ウィンドウには既定の個別公開制御を適用する。アプリ識別方法・登録設定の適用範囲等は設計対象とする。
- 非公開の用途は区別する。作業全体を見せたくない場合はタブレット自体をローカルとし、他者には表示しない。一部の操作だけを見せたくない場合は公開中のタブレットでも画像選択などの操作に伴うウィンドウの表示可否を扱う必要がある。
- タブレット自体の共有状態とPCウィンドウの公開状態は独立した概念として扱う。
- タブレット自体の利用形態は個人専用・指定利用者共用・全員共用から選択可能とする（C案採用）。タブレットの把持・移動・配置等の利用権限、PCウィンドウ閲覧権限、PCウィンドウ操作権限を独立して管理する。タブレットを手渡してもPC操作権限は自動付与しない。個人専用とローカル非表示は別概念とする。画像選択等の関連ウィンドウの詳細定義は未確定。

- 関連ウィンドウの基本表示方式はWindows上でのウィンドウ間の関係に従う（C案採用）。メニューやダイアログは対象タブレット上で扱い、独立して操作できるウィンドウは別タブレットへの割り当ても考慮する。具体的な識別・表示方法は技術検証対象とする。

- 関連ウィンドウの公開設定は既定で非公開とし、関連ウィンドウの種類ごとに利用者の公開設定を記憶する（C案採用）。非公開のメインウィンドウに付随するウィンドウが意図せず単独公開されないようにする。種類識別方法、設定の記憶範囲、操作・配信上の詳細は未確定。

- PCウィンドウの公開対象は同一インスタンスの全参加者または指定した参加者から選択できる（C案採用）。閲覧可能範囲と操作権限は独立する。
- 他者へのPC操作権限はPCウィンドウ単位で付与する（B案採用）。タブレットの割り当て変更時に旧ウィンドウの操作権限を新ウィンドウへ引き継がない。PC全体への遠隔操作権限の付与を要件としない。許可対象外のウィンドウへの入力を確実に防止できるかを技術検証する。
- 同一PCへの複数利用者の入力は初版ではPC単位で排他制御する（A案）。操作権限の付与と実際の入力占有を分離し、複数人に権限を付与可能とする。PC所有者は操作権を取り戻せる。異なるPCへの入力は並行可能とする。将来的なウィンドウ単位の排他制御（B案）および入力デバイス・アプリの対応状況に応じた同時入力（C案）を想定する。ゲームの試遊・複数人プレイ等をC案の利用例とし、初版のPC単位排他を恒久的な制約としない設計を目指す。B/Cの具体的な実現方法・対応時期は技術検証後に判断する。
- 入力占有は、操作権限のある利用者によるタブレットの把持・操作等の自然な利用行為に伴って自動取得する方式を基本とする。別途取得・返却操作を必須としない。他者が同一PCの入力を占有中は取得できない。把持に伴う占有は手放すことで解除し、机上のタブレット等の非把持操作にも対応する。独立した入力デバイスにも同じ原則を適用する。PC所有者は操作権を回収可能とする。把持に伴う占有取得とWindowsウィンドウのアクティブ化は別とし、実際のPC入力時に後者を行う。非把持操作の占有解除条件・競合時の状態表示等は設計対象とする。
- VRChat向けにワールドギミック版とアバターギミック版の両方を用意することを目標要件とする。両版の機能範囲はVRChat公式SDKの制約を検証して決める。
- ワールドギミック版とアバターギミック版はそれぞれ単独利用可能とし、対応ワールドでは相互連携可能とする（C案採用）。共通PC連携システムを利用し、アバター版は非対応ワールドでの個人作業、対応ワールドでは共同作業との連携を目標とする。両版の同一機能は要求しない。
- アバターギミック版をワールドギミック版より先行して検証・開発する（B案採用）。理由は既存のもくもく会コミュニティに、ワールド改修を要求せず持ち込みやすくするため。共通PC Bridgeの方針を維持する。非対応ワールドにおけるPC画面の他者への共有を最優先の成立性検証とし（B案採用）、利用側の追加導入不要という目標も維持する。アバター版の機能実現性、ワールド版との機能分担は検証結果により判断する。

- アバターギミック版の最優先技術検証は静止画、連続画像、リアルタイム映像の順で進める（C案採用）。外部PCから任意の画像を他者のタブレット表示へ伝達できるかを確認し、更新可能性、解像度・更新頻度・遅延を測定し、作業共有に適するか評価する。既存ワールドの改修および利用側の追加導入を要求せず、公式対応機能を利用してクライアント改造を必要としないことを検証条件とする。具体的な伝達方式・各段階の合格基準は未確定。
- 最優先技術検証の実施方式は単純な表示変更から段階的に検証する（B案採用）。静止画共有に先立つ予備検証として AV-01（外部PCからアバター上の表示変更）、AV-02（他者への表示変更同期）を実施し、AV-03（任意画像の伝達・表示）、AV-04（解像度・更新頻度・遅延の評価）、AV-05（PCウィンドウ表示への適用可否判定）へ段階的に進む。既定の静止画・連続画像・リアルタイム映像の順序を維持し、各段階で継続可否を評価する。予備検証の成功を任意画像や実用映像共有の成立とは扱わない。検証構成・方式・判定基準は個別に確定する。
- 静止画共有の方式は、事前定義した表示・画像の切替による基本経路確認を先行させ、その後に任意画像のピクセル情報伝達を検証する（C案採用）。AV-01・AV-02を基本経路確認、AV-03を任意画像伝達の検証に対応付ける。8×8モノクロ画像はAV-03の初期検証候補とし、具体的なデータ表現、同期方式、合格基準は未確定とする。事前定義画像の切替成功のみでは任意画像共有の成立と判断しない。
- AV-01はOSCを利用し、事前定義色の切替と任意RGB値による色指定を順番に検証する（C案採用）。外部PCからアバターパラメーターを制御し、Animator経由でタブレット画面のマテリアル表示を変更する構成を検証対象とする。合格基準は AV-01-01（指定した表示状態への切替）、AV-01-02（指定したRGB値の反映）、AV-01-03（連続した表示変更）、AV-01-04（専用ワールドギミック不要）とする。他者への同期はAV-02で確認する。検証環境、具体的な設定、測定方法は準備工程で確認する。未実施。
- AV-01-E01は既存のアバター制作環境から分離した新規検証専用プロジェクトを使用する（B案採用）。Windows 11、Unity 2022.3.22f1、VRChat Creator Companion、VRChat SDK - Avatars、OSC、PC版VRChatを対象とし、プロジェクト名は SansaWorkSpace-AvatarProbe とする。検証用モデルは既存のものを流用可能とするが、既存Animator・Expression Parametersの干渉を避ける。配信サーバーは不要。2026-12-30 (JST) 利用者提出スクリーンショット3点（04:19:46、04:20:31、04:21:13）により、SansaWorkSpace-AvatarProbeの起動、Unity 2022.3.22f1、VRChat SDK - Avatars/Baseの導入、Consoleのエラー0件、SDK Control PanelのAuthentication画面表示を確認し、AV-01-E01をPASSとする。SDKへのログイン・アバター登録、実機動作は未確認。プロジェクトの実保存先・SDKの個別バージョンは画像からは未確認。
- AV-01-E02はVRChat SDK公式サンプル Avatar Dynamics Robot Avatar PC を使用。2026-12-30 (JST) 利用者提出スクリーンショット（05:00:05）から、サンプルシーンの表示、Hierarchy上の Tutorial_Robot_Avatar_Dynamics_Demo_v1、VRC Avatar Descriptor、Humanoid、Consoleエラー0件を確認しPASSとする。シーンは未保存の変更あり（*表示）。アバターのアップロード・実機動作は未確認。次はAV-01-E03のタブレット表示設定を行う。
- AV-01-E03-A/B: 当初のOK回答時点ではTabletProbeが未作成であることが判明したため、作成手順を再提示。2026-12-31 (JST) 利用者からTabletProbe作成後、TabletProbeMaterial（Unlit/Color）の赤・緑・青の表示確認および白に戻して保存したとの報告あり。A/Bの表示準備を完了扱いとする（利用者報告、画像による独立確認なし）。次はAV-01-E03-C（Animation設定）を行う。OSC経由の表示変更・他者同期は未検証。
- AV-01-E03-Cは利用者提出スクリーンショット（2026-12-31 08:59:10）によりTabletProbe_WhiteのAnimationウィンドウ表示とアバター直下のTabletProbeを確認。色プロパティの登録・動作確認は未完了。UnityプロジェクトのGitHub管理を先行するため中断する。
- Unity検証プロジェクトを同一リポジトリの develop / verification/vrchat/SansaWorkSpace-AvatarProbe/ に登録する方針を採用（2027-01-01 利用者承認）。製品用src/と分離する。Assets（再配布可能なもの、.meta含む）、ProjectSettings、依存定義・ロックファイルを管理し、生成物・ローカル設定・復元可能なVRChat SDK本体を原則除外する。公式サンプルの再配布条件を登録前に確認する。バックアップ、管理対象審査、登録、クリーン環境での復元確認の順で進める。現時点でUnityプロジェクトは未登録。
- AV-01-GIT-01: 2027-01-01 利用者提出Robocopyログでバックアップ成功を確認（終了コード1、1,439ファイルコピー、失敗・不一致0、43.34 MB表示）。元プロジェクト D:\WORKPLACE\M1SH\DEV\Verification\SansaWorkSpace\SansaWorkSpace-AvatarProbe、バックアップ D:\WORKPLACE\M1SH\DEV\Backups\SansaWorkSpace\AV-01-GIT-01\20270101-165757-716。ファイル単位のハッシュ比較・復元は未実施。Assets配下にTabletProbe_White.anim・TabletProbeMaterial.matが確認できる一方、PCサンプルシーンはPackages/com.vrchat.avatars/Samples/Dynamics/Robot Avatar/配下に存在し、Assets配下の検証シーンはログで確認できない。AV-01-GIT-02ではシーンの保存状況、サンプルのLicense.txt、VPM依存定義とPackages/.gitignoreを確認する。SDK除外による検証状態消失を防ぐ。
- AV-01-GIT-02（確認結果）: 利用者提出ログによりAssets配下の.unityファイルなし、Packages/.gitignoreが /*/ と !com.vrchat.core.*/ の2規則、VPM依存・ロックは com.vrchat.avatars/base 3.6.1、com.vrchat.core.vpm-resolver 0.1.29 であることを確認。Robot AvatarのLicense.txtは2022-02-24版Distro License。公式Materials License Agreement 2.4では無償・VRChat内用途限定に加え受領者の条件同意等が必要で、無条件のOSS配布ではない。公式VPM source-control文書はSDK本体の除外、Resolverの登録を推奨。参照: https://hello.vrchat.com/legal/sdk および https://vcc.docs.vrchat.com/vpm/source-control/ 。検証用シーンがSDK除外で失われるリスクが確認されたため、サンプル由来シーンの保存・公開方法を決定してから登録する。SDK更新やGitHubへのUnityファイル登録は未実施。
- AV-01-GIT-02: 利用者はB案（VPMで公式SDK・サンプルを復元し、独自Editor拡張で検証シーンをローカル生成）を承認。SDK本体・公式サンプル・サンプル由来の生成シーンは公開Git管理対象外とし、復元用Resolver、依存定義・ロック、独自アセットおよび生成処理を管理する。生成先候補 Assets/SansaWorkSpace/Generated/、生成処理候補 Assets/SansaWorkSpace/Editor/AvatarProbeSetup.cs。現行の手動検証成果は既存バックアップに保持する。生成処理の詳細要件・設計・テストは未確定、実装は未着手。
- AV-01-GIT-03-R: 自動生成の実行方式はUnity Editorメニューとコマンドラインの両方に対応し、生成本体を共通化するC案を採用（2027-01-02）。基本要件案 GEN-REQ-001〜010（公式サンプル利用、原本非変更、ローカル生成、検証オブジェクト設定、Material/Animation/Animator設定、再現性、結果・異常ログ、サンプル由来生成物のGit除外、後続検証への対応、無断上書き禁止）を設計の前提として扱う。詳細設計・テスト仕様・実装は未着手。
- AV-01-GIT-03-D: 既存生成物の扱いはC案を採用（2027-01-02）。通常生成は既存生成物があれば中止し、明示的な再生成指示のみで置換可能とする。再生成前に共通バックアップルートへ既存生成物を退避し、生成失敗時は以前の状態を維持する。Editorメニューとバッチ実行で同じ動作保証を適用する。SDK・元サンプル・生成対象外の利用者データは変更しない。具体的な生成単位・入出力・失敗時処理は詳細設計で確定する。
- AV-01-GIT-03-D2: 生成単位は共通生成処理と検証項目別プロファイルを組み合わせるC案を採用（2027-01-02）。検証項目別の独立した生成先を持ち、指定項目だけを再生成できる。初回はAV-01のみとし、AV-02以降は必要に応じて追加する。項目間依存関係の扱いは必要時に設計する。
- AV-01-GIT-03-D3: 初回生成詳細設計を承認（2027-01-02）。AV01プロファイル、公式Robot Avatar PCシーン（復元されたSDKを使用）、新規/明示再生成、Generated/AV01/AV-01-AvatarProbe.unity、成否・生成先・エラーログ、共通バックアップを入出力とする。初回対象はAV-01-E03-A/Bの再現（アバター直下TabletProbe、薄型Cube、local position (0.4,1.2,0.4)、rotation (0,0,0)、scale (0.32,0.20,0.01)、Colliderなし、Unlit/Color、初期白）。Animation/Animator/OSC設定は後続。Git管理対象外Generated配下の作業領域で生成と検証を行い、成功時のみ確定する。既存生成物は明示再生成時のみバックアップ後に置換、失敗時は旧状態を維持。Windows Tempは使用しない。

- 共通タブレットに必要な機能を追加・組み合わせる構成を基本とし、用途別の構成済みプリセットも提供する（C案採用）。PCウィンドウ表示・操作以外の機能も対象とする。作業用、運営用、設備操作用等の構成は例であり、初版の詳細な提供機能・プリセット構成は未確定。

- PCアプリケーションの音声はアプリケーション単位で共有する方針とする（C案採用）。映像と音声の公開設定は独立させる。タブレット、プロジェクター連動スピーカー、個人用ヘッドホン等への出力を想定する。独立した仮想出力デバイスは構成候補とし、具体的な出力先制御とWindows側でのアプリケーション・ウィンドウ単位の音声分離の成立性を技術検証する。
- 音声拡張は広域発話（拡声器）とトランシーバー（明示的に参加したチャンネルでの遠距離双方向音声通信）を独立した機能として扱う。
- トランシーバーはPTT（ボタン押下中のみ送信）方式と通話方式（チャンネル参加中の双方向通話）を切り替え可能とする（C案採用）。通常会話とは論理的に独立した通信機能とする。

## 保留事項・検証対象

- タブレットへのウィンドウ割り当て操作をSteamVRオーバーレイで行う構成は検討案。タブレット識別、情報交換、位置姿勢追従の方法は未確定。
- VRChatワールドと外部PC連携システムの通信経路、低遅延入力・映像表示の成立性、利用規約への適合性は未検証。クライアント改造を要しない方式を検討する。公開側のみがPCアプリおよび必要なギミックを用意し、利用側に追加導入を要求しない形態で、閲覧と許可された操作等が成立するかを検証する。
- Windows上でのウィンドウキャプチャ、複数配信負荷、フォーカス制約、ポップアップ、ペン筆圧・傾き、6DoF入力の動作は未検証。
- 映像配信品質の具体的な制御方法・数値目標、PCアプリケーション音声の分離・出力先制御・VRChat上での再生方式は未確定。
- コピー＆ペーストの初版対応形式・アプリ固有形式の転送成立性、他PC間の転送許可の方向・失効処理等の詳細、公開対象の識別・配信側での制御、公開設定登録・適用の詳細、関連ウィンドウの詳細定義・公開制御、操作権限の付与・解除、入力占有の具体的な解除条件・競合時の状態表示、B/C案の入力分離・同時入力の成立性、投影の終了条件・競合制御の詳細は未確定。既存提案を承認済みとは扱わない。
- 広域発話とトランシーバーの参加・送受信範囲、モード切替主体、役割・権限、VRChatでの実現性（通常会話とチャンネルの送信先を独立制御できるか）を検討する。無断聴取を前提としない。
- ワールドギミック版はUdon、ワールド映像プレイヤー、プレイヤー音声制御等を候補とし、アバターギミック版は許可されたアバターコンポーネントとOSC、ローカル表示用SteamVRオーバーレイを候補とする。アバター単体ではワールド用映像プレイヤーやUdonの機能を利用できないため、同一機能を保証しない。対応ワールドとの連携は要求として確定し、連携経路と外部アプリ併用の詳細は検証対象とする。
- 実装言語、配信プロトコル、ドライバー方式、詳細な数値目標は未決定。

## 次工程

- 要件定義: タブレットの割り当て、表示共有、操作権限、コピー＆ペースト、投影などの未確定事項を順に確認する。次はアバターギミック版の最優先技術検証（既存ワールドでの追加導入不要の画面共有）の第1段階の静止画共有に先立つ AV-01（外部PCからの単純な表示変更）の検証用Unity・VRChat SDK環境の準備（AV-01-E01）はPASS。AV-01-E02（検証用アバター準備）もPASS。AV-01-E03-A/B（板作成・マテリアル設定）は利用者報告により完了。Unity検証プロジェクトのGit管理準備 AV-01-GIT-01（現保存先確認・バックアップ）はログ上PASS。AV-01-GIT-02の管理方式はB案で確定。AV-01-GIT-03-Rの実行方式C案を確定。AV-01-GIT-03-Dの再生成方式C案を確定。AV-01-GIT-03-D2の検証項目別プロファイル方式C案を確定。AV-01-GIT-03-D3初回生成詳細設計を承認済み。AV-01-GIT-03-Tテストケースを利用者承認済み。先行テストコード（GEN-U-001〜014、GEN-I-001のシーン読込・GEN-I-002の構造検査）を登録。T2で静的テストレビューとGit除外設定を整備。次はWindows上での基礎プロジェクト準備・公開適否確認、テスト実行環境構築、生成機能実装、Unityプロジェクト登録、復元確認の順で進める。登録・復元確認後、AV-01-E03-C（Animation設定）を再開し、確定した検証方式と合格基準に沿って具体的な設定・測定手順を確認する。本人向けPC作業や入力操作等の検証は後続とする。AV-02以降の検証方式・判定基準の詳細は未確定。Project Sansa掲載準備として公開用README（日英）を整備し main へマージ済み。利用者の確認を得て要件定義を再開した。READMEは現時点の構想・目標を紹介するもので、正式要件の確定や実装完了を意味しない。
- 要件確定後、対応するHLDocS document_type別仕様・テンプレート・生成プロンプトを最新正本から取得し、正式な要件定義書を作成する。
- 技術検証は要件を実現する手段の評価として実施し、構成・目的・判定基準を先に定義する。結果により手段を見直す場合は利用者の判断を得る。
- 設計、テスト仕様（テスト番号付き、単体テストカバレッジ100%）、実装の順に進行する。

## AV-01-GIT-03-T 検証環境自動生成テスト計画案

状態: 利用者承認済み（2027-01-02）。正式なHLDocSテスト仕様書ではない。単体テストコードと一部の結合テストコードを先行登録。実装・テスト実行は未実施。対象は初回AV01の生成のみ。GEN-REQ-005/009の後続機能は対象外（拡張可能性を確認する）。

### 単体テスト（Unity依存のない判断・進行ロジックを分離、外部処理はテストダブルを用いる）

| テスト番号 | 条件・入力 | 期待結果 | 要件 |
|---|---|---|---|
| GEN-U-001 | AV01・新規・出力先なし・依存完備 | 生成許可、対象出力先が一意 | 001,003,006,009 |
| GEN-U-002 | 未知または不正なプロファイル名、パストラバーサル等 | 拒否、ファイル操作なし、エラー | 003,007,009,010 |
| GEN-U-003 | SDK/サンプル欠落、版不一致、必要対象不明 | 中止、既存物変更なし、理由を出力 | 001,002,007 |
| GEN-U-004 | 新規生成で出力先が存在（空・不完全を含む） | 中止、バックアップ・上書きなし | 010 |
| GEN-U-005 | 明示的再生成、既存物あり | バックアップ成功後に生成、検証成功後に確定 | 006,010 |
| GEN-U-006 | 明示的再生成、既存物なし | 新規相当の生成、不要なバックアップなし（設計補足案） | 003,010 |
| GEN-U-007 | バックアップ失敗 | 中止、既存物不変 | 007,010 |
| GEN-U-008 | 作業領域生成失敗（新規/再生成） | 不完全な生成結果を確定しない、旧状態保持 | 007,010 |
| GEN-U-009 | 生成後の検証失敗（新規/再生成） | 確定なし、旧状態保持 | 006,007,010 |
| GEN-U-010 | 確定処理失敗（新規/再生成） | 失敗報告、以前の状態へ復元、新規では不完全な確定物なし | 007,010 |
| GEN-U-011 | 復元処理自体が失敗 | 成功と扱わずバックアップを保持、復元不能を明示、追加破壊操作なし | 007,010 |
| GEN-U-012 | 成功/中止/失敗の各結果 | 結果コード・生成先・該当するエラー/バックアップ情報が一致 | 007 |
| GEN-U-013 | Editor/バッチの入力変換、欠落/不正引数 | 同一の共通処理へ正規化、異常を拒否 | 006,007,010 |
| GEN-U-014 | 対象外パス、不正な生成先・バックアップ先、作業領域競合 | 中止、SDK/対象外データに書き込まない | 002,008,010 |

### 結合・実環境テスト

| テスト番号 | 操作 | 期待結果 | 要件 |
|---|---|---|---|
| GEN-I-001 | Unity 2022.3.22f1、SDK 3.6.1のクリーンな復元プロジェクトでEditorから新規生成 | 所定のシーンが開ける、参照欠落なし | 001,003,006 |
| GEN-I-002 | 生成シーンのアバター・TabletProbeを確認 | 指定の階層・Transform・MeshRenderer・マテリアル、Colliderなし、白 | 004,005 |
| GEN-I-003 | 色を手動変更し白に戻す | RGB表示、アバター本体に影響なし（OSCは対象外） | 004,005 |
| GEN-I-004 | バッチから別のクリーン環境で同一条件生成 | 正常終了、シーンの意味的同等性、異常時非ゼロ終了 | 006,007 |
| GEN-I-005 | 既存シーンへ手動変更・保存し、通常生成と明示再生成を順に実施 | 通常生成は不変、明示再生成は旧内容・.metaをバックアップし再現 | 006,010 |
| GEN-I-006 | 再生成中の失敗を安全な検証環境で注入 | 旧生成物と.metaのSHA-256一致、エラー報告 | 007,010 |
| GEN-I-007 | 各実行前後のSDK/公式サンプル・生成対象外の利用者ファイルを比較 | ファイル一覧とSHA-256一致 | 002,010 |
| GEN-I-008 | Git除外設定を検証（git check-ignore / git status / git ls-files） | SDK本体・Generated（.meta含む）・キャッシュを除外、Resolverと依存定義・独自資産を管理 | 008 |
| GEN-I-009 | GitHubから別の作業先へ取得、VPM復元、AV01再生成 | 元のローカルプロジェクトに依存せず再現可能 | 001,006,008 |
| GEN-I-010 | バックアップ場所とログを確認 | 共通バックアップルート下に保存、Windows Tempに永続証跡を保存しない | 007,010 |

判定: 全テストPASS、単体テスト対象のカバレッジ100%必須。Unity Code Coverage（2022.3対応版1.2.4は候補）で計測環境を確認し、分岐等の計測対応範囲も確認する。分岐は正常/異常双方のケースで網羅する。テスト・外部SDK・Unity本体は自作コードの計測母集団とは区別し、未計測の自作処理をPASS扱いしない。結合テストの結果を単体カバレッジに合算しない。再現性はシーン構造・プロパティ・参照関係の同等性で判定し、生成GUIDのバイト一致は要求しない。テストの詳細・追加ケースは実装前に確定し、必要時追記する。

参照: https://docs.unity3d.com/ja/2022.3/Manual/com.unity.testtools.codecoverage.html

### テストコード先行登録（AV-01-GIT-03-T1）

格納先: verification/vrchat/SansaWorkSpace-AvatarProbe/Assets/SansaWorkSpace/Tests/Editor/

- GenerationCoordinatorTests.cs: GEN-U-001〜014に対応したNUnitテスト・テストダブル（パラメータ化あり）。
- GeneratedSceneTests.cs: GEN-I-001の生成シーン読込・参照確認（アバターと欠落スクリプト検査）、GEN-I-002の構造・プロパティ検査。GEN-I-003〜010およびGEN-I-001の実際の生成操作・全参照確認は承認済み計画に基づき実環境で実施する。必要に応じて追加の自動化を先行整備する。
- SansaWorkSpace.AvatarProbe.Tests.Editor.asmdef: Editor用テストアセンブリ。生成機能側の SansaWorkSpace.AvatarProbe.Core はまだ存在しないため、現時点でコンパイル・テスト実行可能とは扱わない。
- テストカテゴリ AvatarProbeUnit / AvatarProbeIntegration を分離する。
- テスト用API契約（実装未作成）: namespace SansaWorkSpace.AvatarProbe.Core。GenerationRequest(string profileId, bool regenerate) は ProfileId/Regenerate を保持。GenerationRequestParser.FromEditor(string,bool) と FromArguments(string[]) で正規化。バッチ解析対象はUnity自身の引数を除く生成用引数（--profile AV01、任意の --regenerate）。未知・重複・欠落・不正プロファイルをArgumentExceptionで拒否。GenerationCoordinator(IGenerationBackend).Run(GenerationRequest) が GenerationResult（Code, OutputPath, BackupPath, Error）を返す。GenerationCode は Success, InvalidRequest, PreflightFailed, AlreadyExists, BackupFailed, GenerationFailed, ValidationFailed, CommitFailed, RollbackFailed。IGenerationBackend の契約はテストのFakeBackendを参照。処理失敗時はInvalidOperationException等を想定。Reportで結果を1回通知する。物理的なパス・競合・依存の検査は実バックエンドでも検証する。
- 生成本体は未作成。SDKおよびUnityプロジェクトのコピーは未登録。テストコードは未コンパイル・未実行であり、合格数およびカバレッジは未測定。

### AV-01-GIT-03-T2 テストコードレビュー・Git除外整備

- 静的レビューでGEN-U-001〜014に対応するテストの存在と、GEN-I-001/002の部分自動化を確認した。GEN-U-003の出力存在確認失敗、GEN-U-007の空/欠落バックアップ先、GEN-U-008/009の作業領域後片付け失敗、GEN-U-013のEditor不正プロファイル拒否を追加した。存在確認例外は事前検査失敗として扱い、バックアップ先が利用不可の場合は生成を中止、後片付け失敗は主因と副因を両方報告し旧出力を保持するテスト補足。実ファイル・実パスの安全検査は別途結合試験で確認する。
- プロジェクト直下.gitignoreとPackages/.gitignoreを登録。SDK本体、GeneratedとGenerated.meta、Unityキャッシュ・ローカル設定・テスト結果を除外し、公式VPMのResolver例外規則を維持する。
- 隔離Git環境でgit check-ignoreを16項目確認（除外8、管理候補8）し全PASS。Windows実リポジトリのGEN-I-008および復元試験は未実施。
- AV-01-GIT-03-T2-A利用者ログ: ブランチdevelopチェックでエラーが出たが、PowerShellへの逐次貼付により後続処理が続いた。ローカルHEAD=5b38ac4a27fad1f8e3f249afd867eab876478239、origin/developはbcf80f9まで取得済み。8対象のコピーは成功、Unity 2022.3.22f1確認、git statusは?? verification/。正しいブランチで作業していないためT2-Aは未合格。コピー済みファイルを削除・移動・コミットせず、developへの安全な切替・fast-forward後にバックアップとの一致と状態を再確認する。
- AV-01-GIT-03-T2-A-R1: 利用者提出ログで main からローカル develop を作成・origin/develop追跡設定、HEAD=5c536914fbb6292a6bd206fec1c718599cafd693、必須12項目PASS、コピー8対象が未追跡状態で保持されていることを確認。ブランチ修正PASS。T2-Aのコピー内容の一致と公開適否は未確認。次はT2-B（バックアップとのファイル単位SHA-256照合、公開候補の設定確認）を行う。
- AV-01-GIT-03-T2-B: 利用者ログでコピー対象8項目計84ファイルのSHA-256一致（XR 8、XR.meta 1、SansaWorkSpace.meta 1、依存定義/ロック各1計3、Resolver 47、ProjectSettings 24）、Resolver 0.1.29を確認（B-01/B-02 PASS）。B-03ではPackageManagerSettings.asset 1行、ProjectSettings.asset 4行、UnityConnectSettings.asset 4行の計9行を公開適否確認候補として検出。設定値は未確認。検出自体は異常と扱わず、キーと値の分類のみを追加確認する。Git登録は未実施。
- AV-01-GIT-03-T2-B-03-R1: 利用者提出ログで9候補を分類。ps4NPTitleSecret、metroCertificatePassword、cloudProjectId、organizationId の4項目はEMPTY。PackageManagerSettings.assetのm_Url、およびUnityConnectSettings.assetのm_EventOldUrl、m_EventUrl（2行）、m_ConfigUrlの5項目はUNITY_URL_CANDIDATE（Unityドメイン、ユーザー情報・クエリ・フラグメントなしの分類）。検出候補に非空の秘密情報・ローカルパスは報告されなかった。B-03の候補分類PASS。ただし検索・分類による限定的な確認であり、全ファイルの秘密情報不存在やURLの正当性を保証しない。
- AV-01-GIT-03-T2-C: 利用者提出ログでHEAD=3ce0bef9、承認済み84ファイルのSHA-256再照合、ステージング対象84件（Assets 10、Packages 50、ProjectSettings 24）、全件新規追加かつ許可対象のみを確認しPASS。58件のLF→CRLF警告あり。ログ末尾はページャー表示途中で最終PASS行なし、主要判定と追加一覧は確認済み。改行設定は変更していない。
- AV-01-GIT-03-T2-D: 利用者提出ログで84ファイル新規追加、4,816行追加、developへコミット・プッシュ成功、ローカル/リモートHEAD=28dacd11d1f172b07bcf219b8861d6494a7fd1f4、作業ツリー変更なし、最終PASSを確認。GitHub developからvpm-manifest.jsonを取得し、Avatars/Base 3.6.1とResolver 0.1.29のロックを再確認。mainへのマージは行っていない。基礎ファイルのGit登録完了。
- 次はAV-01-GIT-03-T3としてGit管理下のプロジェクトで依存SDK復元・テスト環境を整備する。先行テストのCore参照先が未実装のため、Unity Editor起動前にVPM CLIの利用可否を確認し、利用可能なら公式の vpm resolve project によるロック済み依存復元を試みる。SDK更新は行わない。参照: https://vcc.docs.vrchat.com/vpm/cli/ 。SDK復元・生成本体のコンパイル・テスト実行・100%カバレッジ判定と独立環境でのGEN-I-009は未実施。
- AV-01-GIT-03-T3-A: 利用者提出ログでdevelop HEAD=43e064346457fdb700b4ab1c1634b8292b3bd890へfast-forward成功。VPM CLIがコマンドとして検出できずPENDING。復元処理は未実行。公式CLI文書の前提は.NET 8 SDK、導入コマンドは dotnet tool install --global vrchat.vpm.cli。次はT3-A-R1として.NET 8 SDK/ランタイムと既存グローバルツールを確認し、必要ならユーザー環境に公式CLIを新規導入する。既存ツールの更新やSDKの更新は行わない。
- AV-01-GIT-03-T3-A-R1: 利用者ログで.NET SDK 10.0.401のみ、Microsoft.NETCore.App 8.0.31/8.0.34を含む.NETランタイム導入済み、グローバルツールなしを確認。.NET 8 SDKの前提チェックでPENDING、CLI導入は未実施。T3-A-R2は既存.NET 10 SDKと.NET 8ランタイムによるCLI導入・起動の成立性を確認する。公式CLI文書は.NET 8 SDKを記載するが、NuGetの安定版VRChat.VPM.CLI 0.1.28はnet8.0対象で、dotnet tool installは対象フレームワーク指定が可能。新規.NET SDK追加を先行せず、CLI 0.1.28に固定して試行する。CLIとUnity内Resolverは別コンポーネントであり、SDK/Resolverの変更は許可しない。参照: https://www.nuget.org/packages/VRChat.VPM.CLI/0.1.28 および https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-tool-install 。
- AV-01-GIT-03-T3-A-R2: 利用者提出ログで既存.NET SDK 10.0.401からVRChat.VPM.CLI 0.1.28（net8.0）のグローバル導入に成功、ツール一覧および vpm --help の正常実行、最終PASSを確認。追加.NET SDK導入なしでCLI実行可能と判定。次はT3-A-R3として指定済みSDK/Resolverバージョンの復元、サンプルの存在、VPMマニフェスト・Git管理状態を確認する。SDK復元は未実施。
- AV-01-GIT-03-T3-A-R3: 利用者ログでdevelop HEAD=cb38ec0cf62bfff430d4583ac3623d47433b0879、VPM CLI 0.1.28+4747c32ac685cdc0a1e1aef77a9d49316aa9c13a、resolve成功、Avatars/Base 3.6.1およびResolver 0.1.29のpackage.jsonバージョン照合PASSを確認。Robot Avatarサンプル確認工程は存在チェックを通過したが、シーン一覧はログに表示されず個別名未確認。R3-06でvpm-manifest.jsonのSHA-256変化を検出して停止（R3全体PENDING、R3-07/08未実行）。次はR3-06-R1としてGitとの差分、JSONの実質的変化、サンプル一覧、SDKのGit除外を読み取り専用で確認する。差分内容を確認するまではマニフェストの上書き、コミット、再復元、Unity起動を行わない。
- AV-01-GIT-03-T3-A-R3-06-R1: 利用者ログでGit変更はvpm-manifest.jsonのみ（7行追加・7行削除）。dependencies/lockedのResolver項目順序の変更のみで、全パッケージ名・バージョン・依存関係は一致。GitのindexはLF、作業ファイルはCRLF（i/lf w/crlf）。GitHub developの同マニフェストblob ad94338f682141e3956d8d487b9c03ad6bcf2652とも意味内容が一致。Robot Avatar Android/PCの2シーンの存在、Avatars/BaseのGit除外・未追跡を確認。SDK復元判定PASS、整形差分以外の問題なし。R3-06-R2では変更後マニフェストを共通バックアップルートへ退避し、当該ファイルのみGitの管理状態へ戻し、依存パッケージが保持され作業ツリーが清浄であることを確認する。再復元・SDK更新・Unity起動は行わない。
- AV-01-GIT-03-T3-A-R3-06-R2: 利用者提出ログによりレビュー済み差分のみを確認し、マニフェストを D:\WORKPLACE\M1SH\DEV\Backups\SansaWorkSpace\AV-01-GIT-03-T3-A-R3-06-R2\20270102-152643-883\vpm-manifest.json へハッシュ照合付き退避後、当該ファイルのみGit管理状態へ復元。作業ツリー清浄、Avatars/Base 3.6.1とResolver 0.1.29の保持、develop HEAD=361032a7d4d610cc091bd6e60fef0f4faf13a068へのfast-forward、最終PASS確認。T3-A SDK復元準備完了。Unityコンパイル・独立環境復元GEN-I-009は未確認。
- AV-01-GIT-03-T3-B（計測方式の検討、未承認）: Unity 2022.3用Code Coverage 1.2.4の公式互換情報を確認。1.2系公式技術文書では分岐カバレッジ未実装、Editor内計測のみ。Unityの分岐欄0を実測値として扱わない。CoverletはSDK形式.NETプロジェクトのline/branch/methodを計測可能。A=Unityのみ（分岐数値未計測）、B=Unity非依存Coreを.NET/NUnit/Coverletで計測しUnity結合試験を別実施、C=BにUnity Code Coverageを併用しUnity内の計測可能範囲も確認。Cを推奨するが未承認。共通ソースを二重実装せず、単体対象の全カバレッジ100%は変更しない。Unity固有処理の分岐未計測はPASSとせず、単体対象/結合対象と残存判断処理の扱いは設計・テストで明示する。参照: https://docs.unity3d.com/ja/2022.3/Manual/com.unity.testtools.codecoverage.html ; https://docs.unity3d.com/Packages/com.unity.testtools.codecoverage@1.2/manual/TechnicalDetails.html ; https://github.com/coverlet-coverage/coverlet 。導入・実装は未着手。
- AV-01-GIT-03-T3-B: 利用者C案承認（2027-01-02）。.NET/NUnit/CoverletによるCore単体計測とUnity Test Framework/Code Coverageの併用を確定。既存GenerationCoordinatorTests.csはSystem、Collections.Generic、NUnit、Coreのみ参照しUnity非依存。GeneratedSceneTests.csはUnity依存のため結合側専用。UnityのmanifestはTest Framework 1.1.29、lockはcom.unity.ext.nunit 1.0.6。Coreの実装は未作成。
- AV-01-GIT-03-T3-B1（詳細構成案、未承認）: UnityプロジェクトAssets/SansaWorkSpace/Core/をCoreソース正本、既存Tests/Editor/GenerationCoordinatorTests.csを単体テスト正本とし、Unity外のverification/vrchat/dotnet/AvatarProbe/にSDK形式Core/Testプロジェクトを置き、明示的な相対パスCompile Includeで共通ソースを参照する。Unity依存のGeneratedSceneTests.csは.NETに含めない。CoreはUnity互換のnetstandard2.1を候補、外部テストは導入済み.NET 10 SDKでnet8.0を候補とし、Unity互換C#言語/APIとNUnit共通APIを使用する。個別パッケージ版は互換性確認後に固定する。Unity側はCode Coverage 1.2.4を候補とする。閾値は単体対象Coreのline/branch/method各100%、母集団・各ファイル・テスト実行件数・失敗/スキップ・空レポートを検証し、結合試験結果と混ぜない。計測用の独立した小規模プローブにより全網羅PASS/未網羅FAIL/空結果拒否を先に検証し、本体カバレッジに合算しない。Unityで未計測の分岐は計測済みとしない。証跡は共通バックアップルートへ保存。構成承認後にテスト環境の具体版・計測器検証ケースを確定し、実装に進む。
- AV-01-GIT-03-T3-B1: 利用者承認（2027-01-02）。共通ソース・共通単体テストの配置と、Unity外SDK形式プロジェクトによる参照方式を確定。
- AV-01-GIT-03-T3-B2（計測環境の固定版・検証仕様案）: .NET SDK 10.0.401、Core netstandard2.1、テスト net8.0、Microsoft.NET.Test.Sdk 17.11.1、NUnit 3.13.3、NUnit3TestAdapter 4.6.0、coverlet.msbuild 6.0.4、Unity Test Framework 1.1.29およびCode Coverage 1.2.4に固定する案。NuGetの各版公開情報およびUnity 2022.3の.NET Standard 2.1支持を確認済み。ただし最新版追従は目的ではなく、組み合わせの実動作は未確認。NUnitのUnity内版は同一ではないため共通API範囲を実コンパイルで確認し、外部NuGet NUnitをUnityへ導入しない。SDKは専用global.jsonで固定、直接依存版は明示、NuGetロックを取得後に固定する。計測は対象アセンブリ限定、Debug/PDB付き、Coverlet MSBuild閾値100・Minimum（line/branch/method全て）および未丸め実測カウントとファイル/アセンブリ一覧・TRXテスト件数の独立検証で行う。参照: https://www.nuget.org/packages/Microsoft.NET.Test.Sdk/17.11.1 ; https://www.nuget.org/packages/NUnit/3.13.3 ; https://www.nuget.org/packages/NUnit3TestAdapter/4.6.0 ; https://www.nuget.org/packages/coverlet.msbuild/6.0.4 ; https://docs.unity3d.com/2022.3/Documentation/Manual/dotnetProfileSupport.html 。
- COV-001～006（独立計測プローブ試験案）: COV-001 全分岐・全メソッド・全行を実際に通過し全数値100%・テスト成功・対象一致でPASS。COV-002 複数行の条件分岐の一方を未実行にし未計測行が1以上、閾値によりFAIL（同時に分岐も未網羅可）。COV-003 同一行の条件式片側のみ実行、行/メソッドが100%で分岐が100%未満となることを確認してFAIL（具体的IL分岐の出力はDebug計測で実証）。COV-004 独立した1メソッド未呼出、未網羅メソッド1以上でFAIL（行も未網羅可）。COV-005 選択テスト0件、または欠落/空/壊れたレポートを独立判定でFAIL。COV-006 計測対象アセンブリまたは予定したソースファイルが欠落したレポートを独立判定でFAIL。陰性試験はテスト自体の正常終了と期待したカバレッジ欠落/証跡不備を区別し、単なる非ゼロ終了を合格にしない。各シナリオを別の証跡ディレクトリで実行、共通バックアップルート下にTRX、カバレッジ、コマンド、終了コード、SDK/パッケージ版を保全する。製品CoreやUnityの実際のカバレッジへ合算しない。版/検証仕様は提案段階、テストコード・プローブ実装はまだ未作成。
- AV-01-GIT-03-T3-B2: 利用者承認により固定版およびCOV-001～006の検証仕様を確定（2027-01-02）。
- AV-01-GIT-03-T3-B3: 検証テストコードを先行登録（develop）。verification/vrchat/dotnet/AvatarProbe/CoverageProbe/Tests/ProbeScenarioTests.cs（b62d2fe）はCOV-001～004の独立カテゴリ各1件、未網羅ケースでもNUnitの値検査は成功する契約。MeasurementProbeの静的MultiLine(bool)→11/22、SingleLine(bool)→33/44、Independent()→55を要求。GateTests/CoverageEvidenceTests.cs（e953ae9）は合成TRX/ネイティブCoverlet JSONによるCOV-001～006のゲート契約テスト27ケース（静的集計、実際の収集未確認）。CoverageEvidenceGate.Evaluate(trxXml, coverageJson, expectedModule, expectedSources, expectedTests)→CoverageVerdict（Code, TotalLines/Branches/Methods, UncoveredLines/Branches/Methods）を要求。CoverageVerdictCode: Pass, IncompleteCoverage, InvalidTestEvidence, TestCountMismatch, TestNotPassed, InvalidCoverageEvidence, TargetMismatch。ソース/アセンブリの完全一致、非空証跡、テスト数/個別結果、行・分岐・メソッドの未訪問件数を確認。2ファイルを再取得して登録内容一致を検証済み。プローブ本体・ゲート本体・固定版プロジェクト・実証ランナーは未作成、コンパイル・テスト未実行、カバレッジ未計測。次はテストコードの契約に従って検証用プログラムおよび実行環境を実装し、計測結果から不足するテストがあれば補う。実行時のCOV-005/006の対照試験とゲート自身の単体カバレッジは別途確認する。
- AV-01-GIT-03-T3-B4: 利用者承認後、先行テスト正本を再取得。COV-005/006を23ケース補強（b2fdca6、GateTests静的集計50ケース、ProbeScenarioTests 4件）。TRX不正構造/カウンタ/非成功結果、JSON不正階層/負値/重複キー/型/ゼロ分岐、予定ソースの空・重複、パス区切り正規化の対照を追加。CoverageProbe/Probe/MeasurementProbe.cs（60b2c4d）を契約どおり実装。CoverageProbe/Gate/CoverageEvidenceGate.cs（da88cae）を実装。ゲートはTRXのDTD禁止・必須カウンタ/個別結果・期待件数を検査、CoverletネイティブJSONの対象アセンブリ/ソース集合完全一致、重複JSONキー、不正値、空測定を拒否し、ファイル単位の行ヒット集合・メソッドの行訪問・IL分岐ヒットを整数カウントする。計測対象の分岐総数0は今回の前提では証跡不正（分岐なしの別対象への一般化は未実施）。ソースパスの区切りだけ正規化、その他はOrdinal一致。ゲート単独では実行コマンド終了コード/閾値理由/新鮮な証跡/バイナリ・ソース一覧の真正性を保証しないため、実行ランナー側で独立確認する。追加3ファイルをGitHubから再取得し内容一致を確認。固定版csproj/global.json、NuGetロック、実行ランナーは未作成。コンパイル・テスト・カバレッジ未実行。次はT3-B5固定版プロジェクト・依存復元を整備し、計測ゲート自身を含むテスト網羅・実証を進める。
- AV-01-GIT-03-T3-B5: 利用者承認後、verification/vrchat/dotnet/AvatarProbe/配下に専用global.json（10.0.401、rollForward disable、安定版限定）、.gitignore（bin/obj/テスト出力除外、packages.lock.jsonは管理候補）、Directory.Build.props（lock生成、Debug portable PDB、最適化なし、決定的ビルド）およびCoverageProbe配下4 csprojを登録。Probeはnetstandard2.1、Gateと独立した2テストプロジェクトはnet8.0。テストプロジェクトは承認済み4 NuGet直接依存を完全版指定し各対象ライブラリのみ参照、Compile対象を明示。最後の設定コミット48c3bbb、全7ファイル再取得一致。次に利用者Windows環境で専用ディレクトリからdotnet --version、test 2プロジェクトの初回restore（NuGet公式ソース）とlock生成、--locked-mode再restore、Debug build、--list-tests（実テストはまだ実行しない）を行う。4 lockファイルを回収・レビューして後でGit登録する。実行環境のライセンス・パッケージ復元・コンパイル・テスト収集は未確認。Unityプロジェクト、SDK、製品Coreは変更していない。
- AV-01-GIT-03-T3-B5-A: 利用者ログ（D:\WORKPLACE\M1SH\DEV\Backups\SansaWorkSpace\AV-01-GIT-03-T3-B5-A\20270102-225745-530\verification.log）でdevelop HEAD=23d0e6e36e16f6b32082c0519e1fd6aff62e192f、SDK 10.0.401、初回restore・locked restore・Debugビルド4アセンブリ成功（ログ上エラー/警告表示なし）、テスト収集Probe 4件/Gate 50件一致、未追跡lock4件のみを確認しPASS。SHA-256: Probe=B9F33D012953931D32D61ECE89214551E9AC965F411C3CFDA3210DE94AB75917、Gate=3CC7952787BE7D43489891EC4A98F0D089AB0CEDB68A61DA0244C43DF6A02398、Tests=C8CA7B45C7D598C6F4CAA74261CFE6B35D7E97CB550C6BADBDF77B52A3370FD4、GateTests=8B5A585B055B08B3202BD864ED0CA8448BC48EC64500658C1803582EA25E7D76。次はT3-B5-Bとしてロック内容/直接依存版/ハッシュ・Git対象を確認し、登録前のレビューを行う。テストは収集のみ、実行・カバレッジ未計測。
- AV-01-GIT-03-T3-B5-B: 利用者ログにより4ロックファイルのSHA-256再照合、Git変更対象一致、Probe netstandard2.1/Gate net8.0の外部直接依存なし、Tests/GateTests各4直接依存（承認版）および各7推移依存と1プロジェクト参照、必要ロック項目、4件のバックアップ照合がすべてPASS。推移依存: Microsoft.CodeCoverage 17.11.1、Microsoft.NETCore.Platforms 1.1.0、Microsoft.TestPlatform.ObjectModel 17.11.1、Microsoft.TestPlatform.TestHost 17.11.1、NETStandard.Library 2.0.0、Newtonsoft.Json 13.0.1、System.Reflection.Metadata 1.6.0。証跡 D:\WORKPLACE\M1SH\DEV\Backups\SansaWorkSpace\AV-01-GIT-03-T3-B5-B\20270102-230044-880。次はT3-B5-Cとしてdevelop同期後に4ファイルのみバックアップ照合・ステージング検査・コミット・プッシュする。現時点でロックファイルは未登録、テスト実行未実施。
- AV-01-GIT-03-T3-B5-C: 利用者ログによりreview済み4 lockのみSHA-256バックアップ一致・stage、コミット110a86f747c0adadeef408dae67d02e2fa2d4a2f・push成功、local/remote HEAD一致・作業ツリー清浄を確認しPASS。GitHub developから4 lock再取得、想定フレームワーク・直接依存版一致を確認。T3-B5固定.NET環境の登録完了。次はT3-B6-Aとしてゲートの50単体テストをまず実行し、Coverletでゲート本体の初期カバレッジを取得する（閾値による打切りは初回診断では行わないが100%未満を合格としない）。テスト結果/TRX・生JSONを共通バックアップルート下に保存。実測COV-001～004、005/006実環境対照、ゲート自身の100%判定、Unity計測環境は未完了。
- AV-01-GIT-03-T3-B6-A: 利用者ログ（D:\WORKPLACE\M1SH\DEV\Backups\SansaWorkSpace\AV-01-GIT-03-T3-B6-A\20270102-233735-740）でHEAD=9418daeb3cd0d06466c6cf50514070863bb3b402、locked restore/Debug build・全50/50テスト成功、失敗/skip0。Coverlet初回計測line99.3%、branch95.45%、method100%、対象はAvatarProbe.CoverageGate.dll/CoverageEvidenceGate.csのみ。未網羅: 旧84行null条件1枝、204-205行空ソース1枝1行、213行totalLines/totalMethods各0条件2枝。100%未達につきカバレッジ判定FAIL、機能テストPASS。作業ツリー変更なし。
- AV-01-GIT-03-T3-B6-A-R1: 先行追加テスト4ケース（1fe7fbc、ルートなしXML2・空source/class2、GateTests計54件）、その後、到達不能条件のみ整理（6425984）。XDocument.Load(XmlReader)はルート欠落時に例外を送出する実装（https://source.dot.net/System.Private.Xml.Linq/System/Xml/Linq/XDocument.cs.html ）のためRoot!を使用し、既存の例外拒否/ルート名検査維持。非空の予定ソース集合と完全一致・各メソッドの行数>0・各ソースの行数>0・checked集計が成功した時点でtotalLines/totalMethodsは正。その2条件の重複検査のみ削除し、分岐総数0拒否を維持。空ソース拒否は残しテスト追加。カバレッジ対象除外/閾値緩和はなし。変更2ファイル再取得一致。再検証待ち、100%達成はまだ未確認。
- AV-01-GIT-03-T3-B6-A-R1（結果）: 利用者ログでHEAD=fe8cd6e213b3fce4896d81fa453ccd89b3eba507、locked restore・Debug build成功、54/54テストPASS（失敗/skip0）、100%閾値有効で終了コード0、対象1アセンブリ/1ソース一致、line/branch/method各100%。生データline points 144、branch82、method16、全未網羅0。作業ツリー変更なし。証跡 D:\WORKPLACE\M1SH\DEV\Backups\SansaWorkSpace\AV-01-GIT-03-T3-B6-A-R1\20270102-235809-685。ゲート単体計測PASS（製品Coreではない）。次はT3-B6-BとしてCOV-001～004の実測を各独立実行/証跡保存し、閾値・TRX・生JSONの未網羅箇所照合を行う。測定した各実証データを固定ゲートへ入力する結合確認とCOV-005/006実環境対照は後続に分離する。

## HLDocS 共通仕様成立判定証跡

参照元: mayusaki3/HLDocS / main / docs/ja-JP/仕様/00_共通
判定日: 2026-12-19 (JST)
対象は共通仕様の成立判定。正式な文書生成の個別条件成立を意味しない。

### 入力文書一覧（全文取得・blob SHA）

- 01_前提条件.md — canonical_title: 前提条件 — blob: b16bc079c954b6b7917bc63828f0f15bde0845d9
- 02_生成プロンプト運用規約.md — canonical_title: 生成プロンプト運用規約 — blob: 9866315db1367ff0a86a914d470125ac4e4d5cc0
- 03_共通ドキュメント構造.md — canonical_title: 共通ドキュメント構造 — blob: a1f1fc4fa7ff523dd23c5417eed2aca609eae5f1
- 04_LLM-MANAGEDブロック規約.md — canonical_title: LLM-MANAGEDブロック規約 — blob: 78492c2ec14ad8f4539ffd406af66fab4e826f70
- 05_Transport_Encoding規約.md — canonical_title: Transport Encoding 規約 — blob: 5eea934162dfdd67cef5c73fde848e6c34a05114
- 06_Traceability規約.md — canonical_title: Traceability（仕様・テスト・コード紐づけ）規約 — blob: e335d64b4b5b6123fc51a6ba7441d3e7b56ce661
- 07_生成フェーズ実行規約.md — canonical_title: 生成フェーズ実行規約 — blob: 78ee9c916d26b3decb9e759e022d9d85ae67e7be
- 08_再作成時不変条件規約.md — canonical_title: 再作成時不変条件規約 — blob: e11f528db8939e7d79822ece0b961c7bad8a95fb
- 09_prompt成立条件規約.md — canonical_title: prompt成立条件規約 — blob: 13f06d5216e66a3d0b0ddd5fc71ad0a74b808d64
- 10_ENUM再掲要件規約.md — canonical_title: ENUM 再掲要件規約 — blob: 6a6cd874c96b8226de66b59ffd5597a0449c009d
- 11_判定テーブル再掲要件規約.md — canonical_title: 判定テーブル再掲要件規約 — blob: aeec08f03cf7a1cd2492dc4036a673bbc3219780
- 12_ドキュメント参照・ナビゲーション規約.md — canonical_title: ドキュメント参照・ナビゲーション規約 — blob: 6a6d0be14390fc51c8e6274df709da9c6c5cd75c
- 13_成果物更新運用規約.md — canonical_title: 成果物更新運用規約 — blob: 04524b99d287a07c8d8b54e0fabcf24ab0607a77
- 14_LLM_WORKSPACE規約.md — canonical_title: LLM_WORKSPACE規約 — blob: e6db6f1f39248fc4e3293dc863bf00a57adbcd8f

### 正規化集合（canonical_titleから識別）

- 前提条件
- 生成プロンプト運用規約
- 共通ドキュメント構造
- LLM-MANAGEDブロック規約
- Transport Encoding規約
- Traceability規約
- 生成フェーズ実行規約
- 再作成時不変条件規約
- prompt成立条件規約
- ENUM再掲要件規約
- 判定テーブル再掲要件規約
- ドキュメント参照・ナビゲーション規約
- 成果物更新運用規約
- LLM_WORKSPACE規約

### 前提条件の構成要素一覧

- 前提条件
- 生成プロンプト運用規約
- 共通ドキュメント構造
- LLM-MANAGEDブロック規約
- Transport Encoding規約
- Traceability規約
- 生成フェーズ実行規約
- 再作成時不変条件規約
- prompt成立条件規約
- ENUM再掲要件規約
- 判定テーブル再掲要件規約
- ドキュメント参照・ナビゲーション規約
- 成果物更新運用規約
- LLM_WORKSPACE規約

### 突合結果

- 前提条件: 提示済（01_前提条件.md）
- 生成プロンプト運用規約: 提示済（02_生成プロンプト運用規約.md）
- 共通ドキュメント構造: 提示済（03_共通ドキュメント構造.md）
- LLM-MANAGEDブロック規約: 提示済（04_LLM-MANAGEDブロック規約.md）
- Transport Encoding規約: 提示済（05_Transport_Encoding規約.md）
- Traceability規約: 提示済（06_Traceability規約.md）
- 生成フェーズ実行規約: 提示済（07_生成フェーズ実行規約.md）
- 再作成時不変条件規約: 提示済（08_再作成時不変条件規約.md）
- prompt成立条件規約: 提示済（09_prompt成立条件規約.md）
- ENUM再掲要件規約: 提示済（10_ENUM再掲要件規約.md）
- 判定テーブル再掲要件規約: 提示済（11_判定テーブル再掲要件規約.md）
- ドキュメント参照・ナビゲーション規約: 提示済（12_ドキュメント参照・ナビゲーション規約.md）
- 成果物更新運用規約: 提示済（13_成果物更新運用規約.md）
- LLM_WORKSPACE規約: 提示済（14_LLM_WORKSPACE規約.md）

### 最終判定

PASS。未提示要素なし。全14要素が一意に対応する。
