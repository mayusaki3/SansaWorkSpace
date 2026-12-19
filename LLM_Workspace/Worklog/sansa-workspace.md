# SansaWorkSpace 作業記録

更新日: 2026-12-19 (JST)
対象: mayusaki3/SansaWorkSpace / develop
管理区分: 作業状態の正本（正式な製品仕様書ではない）

## 現在工程

- 要件定義。初期化完了、タブレットサイズ変更方式を確定。
- main / develop の存在を確認済み。develop のルートには README.md と LICENSE が存在していた。
- HLDocS の公開 main（目次に掲載された版: v0.6.1-preview）を参照する。
- プログラム、要件定義書、設計書、テスト仕様書は未作成。技術検証も未実施。

## 確定事項

- 目的: PC作業の様子をXR空間でも共有し、もくもく会などの共同作業を変革する。
- プロジェクト名: SansaWorkSpace。
- 公開GitHubリポジトリ、main / develop、作業は develop を対象とする。
- PC連携システムをXRプラットフォームから独立させる。初期対応はWindows、VRChat＋SteamVR。将来SansaXR等へ展開する。
- PCの複数ウィンドウを独立した映像ストリームとして扱う。
- 本人の操作系と他者への共有系を分離する。
- タブレットは独立した汎用表示・操作装置とし、PCウィンドウを動的に割り当てる。VRChatではワールドオブジェクトとして扱う。
- タブレット間のコピー＆ペーストを必須要件とする。
- プロジェクターを用意し、タブレットから投影を指示できることを必須要件とする。
- タブレットからウィンドウを操作する行為をVR空間で共有する。
- 入力デバイスを独立したオブジェクトとし、特定タブレットに固定しない。仮想ペン（マウス代替を含む）、対応アプリで使用する3Dマウス等を想定する。
- 入力デバイスの機能適合性と編集・操作権限は別概念とする。
- 操作情報をWindows側に伝え、入力の解釈とアプリへの伝達をWindows・ドライバーに委ねる。入力デバイス追加時も同様とする。アプリごとの独自変換を原則設けない。
- タブレットへのPC入力操作時に対応ウィンドウをアクティブ化する。把持・移動・投影等の空間操作と区別する。

- タブレットのVR空間内の物理サイズとPCウィンドウのサイズを独立した操作で変更できるようにする（C案採用）。

## 保留事項・検証対象

- タブレットへのウィンドウ割り当て操作をSteamVRオーバーレイで行う構成は検討案。タブレット識別、情報交換、位置姿勢追従の方法は未確定。
- VRChatワールドと外部PC連携システムの通信経路、低遅延入力・映像表示の成立性、利用規約への適合性は未検証。クライアント改造を要しない方式を検討する。
- Windows上でのウィンドウキャプチャ、複数配信負荷、フォーカス制約、ポップアップ、ペン筆圧・傾き、6DoF入力の動作は未検証。
- 映像配信解像度の設定・制御方法は未確定。
- コピー＆ペーストの他PC間対応、データ種別、公開範囲、権限、投影の切替・終了・競合時動作は未確定。既存提案を承認済みとは扱わない。
- 実装言語、配信プロトコル、ドライバー方式、詳細な数値目標は未決定。

## 次工程

- 要件定義: タブレットの割り当て、表示共有、操作権限、コピー＆ペースト、投影などの未確定事項を順に確認する。次は表示共有の基本単位と公開範囲。
- 要件確定後、対応するHLDocS document_type別仕様・テンプレート・生成プロンプトを最新正本から取得し、正式な要件定義書を作成する。
- 技術検証は要件を実現する手段の評価として実施し、構成・目的・判定基準を先に定義する。結果により手段を見直す場合は利用者の判断を得る。
- 設計、テスト仕様（テスト番号付き、単体テストカバレッジ100%）、実装の順に進行する。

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
