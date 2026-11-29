"""Round 6 fixes.

1. CoordinatedSpawn rotation was dropped by the SMLHelper->Nautilus shim, so the
   pre-placed AlterraHub Station spawned with Quaternion.identity instead of the
   authored 43.68 deg tilt that fits the terrain -> clipped into the seabed.
   Also self-heal stations already persisted in existing saves.
2. FCS PDA close: Deactivated() called SetFov(0f), which on the current game
   assigns a zero field-of-view (old builds treated 0 as "restore default").
   Combined with the 0.5 s FOV sequence this produced the recoil/stutter.
3. Localization: the external dictionary only contained strings that had been
   hand-translated in the shipped DLL. Static UI text (LanguageDictionary,
   Mod constants, prefab-baked uGUI Text such as "Error-404") stayed English.
   Add the missing entries and walk prefab Text components at runtime.
4. SpawnUWEPrefab used the removed DeferredSpawner.InstantiateAsync overload;
   replace with synchronous instantiation to stop the 14 NullReferenceExceptions.
"""
import json
import re
import shutil
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/FCS")
SRC = ROOT / "src"
INJECT = ROOT / "work" / "inject"

# ---------------------------------------------------------------- translations
# Keys are the exact English literals used by the rebuilt (English) sources.
ZH = {
    # AlterraHubAuxPatcher.LanguageDictionary
    "Request New Card.": "申请新卡。",
    "Create New Account.": "创建账户。",
    "This card number ({0}) wasn't found in the system. Setting balance to {1}.": "系统中未找到卡号（{0}），余额已设为 {1}。",
    "An error has occurred please let FCStudios in the Alterra Corp. know about this error. Thank you and sorry for the inconvenience. Error Code: {0}": "发生错误，请向阿尔特拉公司的 FCStudios 反馈。给您带来不便，深表歉意。错误代码：{0}",
    "There is not enough money on card to perform this transaction.": "卡内余额不足，无法完成交易。",
    "Unable to locate your AlterraHub Account. Please consult your FCStudios PDA.": "无法找到您的 AlterraHub 账户，请在 FCStudios PDA 上查看。",
    "Card Reader": "读卡器",
    "Account Balance: {0}": "账户余额：{0}",
    "Debt Balance: {0}": "欠款余额：{0}",
    "Cart Total: {0}": "购物车合计：{0}",
    "Account New Balance: {0}": "新余额：{0}",
    "New Balance: {0}": "新余额：{0}",
    "Please select a valid card with enough finances to complete transaction.": "请选择一张余额充足的有效卡以完成交易。",
    "No items in the card to purchase!": "购物车中没有可购买的物品！",
    "No more items can be added to the cart!. Please remove items to add more to the cart.": "购物车已满，请先移除部分物品再添加。",
    "Add ores to cash in.": "放入矿石以兑换积分。",
    "Account Total": "账户总额",
    "Transfer Money": "转账",
    "Remove all credit to card before destroying.": "拆除前请将全部余额转回卡内。",
    "ACCOUNT": "账户",
    "WELCOME BACK!": "欢迎回来！",
    "You need x1 {0} and x1 {1} to get a new card.": "补办新卡需要 {0} ×1 和 {1} ×1。",
    "Create an account and get your free card!": "创建账户即可免费获得一张卡！",
    "Full Name": "全名",
    "User Name": "用户名",
    "Password": "密码",
    "PIN (4 Digits)": "PIN 码（4 位）",
    "Enter Full Name...": "输入全名…",
    "Enter username...": "输入用户名…",
    "Enter password...": "输入密码…",
    "Enter pin number...": "输入 PIN 码…",
    "Thank you for registering for a temporary Alterra Account. Your current account balance is {0}": "已为您注册临时 Alterra 账户，当前余额为 {0}。",
    "Error: No debit card detected. There is no card in your inventory. Your account card is needed for validation.Please get you card or request a new on from the account page.": "错误：未检测到借记卡。背包中没有卡，账户卡用于身份验证，请取出卡或在账户页面申请新卡。",
    "[Error] Please refill the following fields and press enter in the field to continue: {0}": "[错误] 请重新填写以下字段并在字段内按回车继续：{0}",
    "Time left till {0} ore processed {1} | Pending {2} (Container Limit: {3}).": "距离 {0} 处理完成剩余 {1} | 待处理 {2}（容器上限 {3}）。",
    "No ores to process.": "没有可处理的矿石。",
    "Please Build on a platform to operate.": "请建造在平台上才能使用。",
    "{0} is now {1}.": "{0} 现已 {1}。",
    "online": "在线",
    "offline": "离线",
    "Change Base Name": "更改基地名称",
    "Click to search for items...": "点击搜索物品…",
    "{0} item is in the blacklist an will not be pulled from the vehicle.": "{0} 在黑名单中，不会从载具中提取。",
    "No vehicles are docked at this base.": "该基地没有停靠的载具。",
    "Negative numbers not allowed": "不允许输入负数",
    "Press {0} to turn device on/off": "按 {0} 开关设备",
    "Device ON": "设备已开启",
    "Device OFF": "设备已关闭",
    "Bulk": "批量",
    "Cooked food items are not allowed in Data Storage Solutions.": "数据存储解决方案中不允许存放烹饪过的食物。",
    "Press ({0}) to open Alterra Hub PDA": "按 ({0}) 打开 Alterra Hub PDA",
    "Similar operation already exists for device {0}": "设备 {0} 已存在相同操作。",
    "Depot is full or doesn't have enough space for your purchase.": "仓库已满或空间不足以容纳本次购买。",
    "Depot cannot be located.": "未找到仓库。",
    "Purchase was successful. Your items will be shipped to your selected base.": "购买成功，物品将配送至您选择的基地。",
    "There was an error loading your account details. Please contact FCStudio about this issue. Please provide your game log located in the Subnautica root folder. \nFileName:\"qmodmanager_log-Subnautica.txt\"": "读取账户信息时出错，请联系 FCStudio 并附上游戏根目录下的日志文件。\n文件名：\"qmodmanager_log-Subnautica.txt\"",
    "To complete your account creation, you need at least one slot to receive your debit card. Please try again once one inventory slot is available in your inventory.": "完成账户创建需要至少一个背包格来接收借记卡，请腾出空间后重试。",
    "Please select a destination for your items to be transferred to. You must have an AlterraHub Depot at a base.": "请选择物品送达地点，您需要在基地建造 AlterraHub 仓库。",
    "Device On: {0}": "设备状态：{0}",
    "Distance Related Power Loss: {0} epm": "距离相关电力损耗：{0}/分钟",
    "WAITING": "等待中",
    "Put in the correct 4 digit pin to unlock the door": "输入正确的 4 位 PIN 码以解锁门",
    "Cannot remove powercell from generator.": "无法从发电机中取出电池。",
    "Valid 4 digit pin required to activate antenna.": "需要有效的 4 位 PIN 码才能激活天线。",
    "Processing Item": "处理中",
    "Ore Value": "矿石价值",
    "Time Left": "剩余时间",
    "Please clear hands (E) to use.": "请空出手（E）后使用。",
    "Your balance has been paid off.": "您的欠款已结清。",
    "Must be built on Base Platform": "必须建造在基地平台上",
    "To change color and pattern/image use the Paint Tool.": "使用喷漆工具可更改颜色与图案。",
    "Connection to station failed! Please visit the AlterraHub Fabrication Facility for assistance.": "连接工作站失败！请前往 AlterraHub 制造站获取帮助。",
    "Connection to station failed! Please visit the AlterraHub Station for assistance.": "连接工作站失败！请前往 AlterraHub 工作站获取帮助。",
    "Your order is now being shipped to base": "您的订单正在发往基地",
    "Your order has been shipped to base": "您的订单已发往基地",
    "NO POWER SYSTEM IN EMERGENCY MODE": "无电力系统，处于紧急模式",
    "Base ID: {0}": "基地 ID：{0}",
    "Added {0} to account new balance is {1}": "已向账户存入 {0}，新余额为 {1}",
    "Press {0} to interact with {1}": "按 {0} 与 {1} 交互",
    # Mod.cs constants (item names / descriptions)
    "FCS Kit": "FCS 工具包",
    "A Kit for FCS items": "FCS 物品安装工具包",
    "Alterra Debit Card": "Alterra 借记卡",
    "This card lets you access your Alterra Account. You must have this card with you to make Alterra Hub purchases.": "此卡用于访问您的 Alterra 账户，进行 Alterra Hub 购物时必须随身携带。",
    "AlterraHub Depot": "AlterraHub 仓库",
    "Holds delivered AlterraHub Orders for pickup.": "存放已送达的 AlterraHub 订单，供您领取。",
    "Transport Drone Terminal": "运输无人机终端",
    "Receives Transport Drones to transfer items to and from the AlterraHub Depot.": "接收运输无人机，在 AlterraHub 仓库之间运送物品。",
    "AlterraHub Station": "AlterraHub 工作站",
    "Drone Port Pad Fragment": "无人机停机坪碎片",
    "Fragment for the Drone Port Pad": "无人机停机坪的碎片",
    "Alterra Hub": "Alterra Hub",
    # prefab-baked uGUI Text / misc static labels
    "Error-404": "错误-404",
    "Cart Amount: {0}": "购物车数量：{0}",
    "Account Details": "账户明细",
    "Store": "商店",
    "Encyclopedia": "百科全书",
    "Settings": "设置",
    "Messages": "消息",
    "Cart": "购物车",
    "Checkout": "结算",
    "Search": "搜索",
    "Back": "返回",
    "Close": "关闭",
    "Confirm": "确认",
    "Cancel": "取消",
    "Submit": "提交",
    "Account Page": "账户页面",
    "Base": "基地",
    "Power": "电力",
    "ON": "开",
    "OFF": "关",
}

# Some source literals contain escaped characters; add exact variants.
ZH.setdefault("Distance Related Power Loss: {0} epm ", "距离相关电力损耗：{0}/分钟")


def patch(path, replacements, label):
    p = Path(path)
    if not p.exists():
        print("MISSING", label, p)
        return False
    s = p.read_text(encoding="utf-8", errors="replace")
    original = s
    for old, new in replacements:
        if old in s:
            s = s.replace(old, new)
        else:
            print("  pattern not found in", label, ":", old[:70].replace("\n", " "))
    if s != original:
        p.write_text(s, encoding="utf-8")
        print("patched", label)
    return s != original


def main():
    # ---- 1. coordinated spawn rotation -------------------------------------
    spawn_fix = (
        "var spawn = new Nautilus.Handlers.SpawnInfo(info.TechType, info.Position);",
        "var spawn = new Nautilus.Handlers.SpawnInfo(info.TechType, info.Position, info.Rotation);",
    )
    for base in (SRC / "FCS_AlterraHub" / "Compat" / "SmlHandlers.cs",
                 INJECT / "FCS_AlterraHub" / "Compat" / "SmlHandlers.cs"):
        patch(base, [spawn_fix], "SmlHandlers.cs rotation")

    # ---- 2. PDA close animation --------------------------------------------
    ctrl = SRC / "FCS_AlterraHub" / "Mods" / "FCSPDA" / "Mono" / "FCSPDAController.cs"
    patch(ctrl, [
        ("            SNCameraRoot.main.SetFov(0f);\n            OnClose?.Invoke();",
         "            SNCameraRoot.main.SyncFieldOfView();\n            OnClose?.Invoke();"),
        ("            sequence.Set(0.5f, false, Deactivated);",
         "            sequence.Set(0.15f, false, Deactivated);"),
    ], "FCSPDAController.cs animation")

    # ---- 4. localize prefab-baked Text --------------------------------------
    loc_targets = [
        SRC / "FCS_AlterraHub" / "Compat" / "FcsLocalization.cs",
        INJECT / "FCS_AlterraHub" / "Compat" / "FcsLocalization.cs",
    ]
    helper = '''
    /// <summary>
    /// Translates static text baked into AssetBundle prefabs (uGUI Text),
    /// which never goes through the game language system.
    /// Only exact dictionary keys are replaced, so dynamic labels are safe.
    /// </summary>
    public static int LocalizeChildText(GameObject root)
    {
        if (root == null) return 0;
        int changed = 0;
        try
        {
            foreach (var label in root.GetComponentsInChildren<UnityEngine.UI.Text>(true))
            {
                if (label == null || string.IsNullOrEmpty(label.text)) continue;
                string translated = Localize(label.text);
                if (!string.Equals(translated, label.text, StringComparison.Ordinal))
                {
                    label.text = translated;
                    changed++;
                }
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[FCS] UI text localization failed: " + ex.Message);
        }
        return changed;
    }
'''
    for p in loc_targets:
        if not p.exists():
            print("MISSING localization", p)
            continue
        s = p.read_text(encoding="utf-8")
        if "LocalizeChildText" not in s:
            idx = s.rfind("\n}")
            s = s[:idx] + "\n" + helper + s[idx:]
            p.write_text(s, encoding="utf-8")
            print("patched", p.name, "LocalizeChildText")

    patch(ctrl, [
        ("            _404.FindChild(\"Message\").GetComponent<Text>().text = AlterraHub.Error404();",
         "            _404.FindChild(\"Message\").GetComponent<Text>().text = AlterraHub.Error404();\n"
         "            FcsLocalization.LocalizeChildText(_canvas.gameObject);"),
    ], "FCSPDAController.cs baked text")

    # ---- station self-heal for existing saves --------------------------------
    station = SRC / "FCS_AlterraHub" / "Mods" / "AlterraHubFabricatorBuilding" / "Mono" / "AlterraFabricatorStationController.cs"
    heal = '''
            // Saves created before the CoordinatedSpawn rotation fix stored the
            // station with identity rotation, which buries part of it in terrain.
            try
            {
                Vector3 authoredPos = new Vector3(82.70f, -316.9f, -1434.7f);
                if (Vector3.Distance(transform.position, authoredPos) < 3f &&
                    Quaternion.Angle(transform.rotation, Quaternion.identity) < 2f)
                {
                    transform.rotation = Quaternion.Euler(348.7f, 326.24f, 43.68f);
                    QuickLogger.Info("[FCS] Restored authored station rotation for existing save");
                }
            }
            catch (Exception ex)
            {
                QuickLogger.Warning("[FCS] Station rotation restore failed: " + ex.Message);
            }
'''
    patch(station, [
        ("            _warpTrans = GameObjectHelpers.FindGameObject(gameObject, \"RespawnPoint\").transform;",
         heal + "            _warpTrans = GameObjectHelpers.FindGameObject(gameObject, \"RespawnPoint\").transform;"),
    ], "AlterraFabricatorStationController.cs self-heal")

    # ---- 5. SpawnUWEPrefab synchronous instantiation -------------------------
    helper_sync = '''            GameObject result;
            try
            {
                result = Object.Instantiate(prefab, transform.parent, false);
                result.transform.localPosition = transform.localPosition;
                result.transform.localRotation = transform.localRotation;
                result.transform.localScale = transform.localScale;
                result.SetActive(true);
                if (removeComponents)
                {
                    Object.DestroyImmediate(result.GetComponent<PrefabIdentifier>());
                    Object.DestroyImmediate(result.GetComponent<LargeWorldEntity>());
                }
                callBack?.Invoke(result);
            }
            catch (Exception ex)
            {
                QuickLogger.Error("SpawnUWEPrefab failed: " + ex.Message);
            }'''
    old_sync = '''            DeferredSpawner.Task deferredTask =
 FcsLegacy.Invoke(DeferredSpawner.instance, "InstantiateAsync", prefab, transform.localPosition, transform.localRotation, true);
            yield return deferredTask;
            GameObject result = FcsLegacy.Get(deferredTask, "result");
            FcsLegacy.Invoke(DeferredSpawner.instance, "ReturnTask", deferredTask);
            result.transform.SetParent(transform.parent, false);
            result.transform.localScale = transform.localScale;
            result.SetActive(true);
            if(removeComponents)
            {
                GameObject.DestroyImmediate(result.GetComponent<PrefabIdentifier>());
                GameObject.DestroyImmediate(result.GetComponent<LargeWorldEntity>());
            }

            callBack?.Invoke(result);'''
    helper_pos = '''            GameObject result;
            try
            {
                result = Object.Instantiate(prefab, position, rotation);
                result.SetActive(true);
                if (removeComponents)
                {
                    Object.DestroyImmediate(result.GetComponent<PrefabIdentifier>());
                    Object.DestroyImmediate(result.GetComponent<LargeWorldEntity>());
                }
            }
            catch (Exception ex)
            {
                QuickLogger.Error("SpawnUWEPrefab failed: " + ex.Message);
            }'''
    old_pos = '''            DeferredSpawner.Task deferredTask =
 FcsLegacy.Invoke(DeferredSpawner.instance, "InstantiateAsync", prefab, position, rotation, true);
            yield return deferredTask;
            GameObject result = FcsLegacy.Get(deferredTask, "result");
            FcsLegacy.Invoke(DeferredSpawner.instance, "ReturnTask", deferredTask);
            result.SetActive(true);
            if (removeComponents)
            {
                GameObject.DestroyImmediate(result.GetComponent<PrefabIdentifier>());
                GameObject.DestroyImmediate(result.GetComponent<LargeWorldEntity>());
            }'''
    helper_class = '''            GameObject go;
            try
            {
                go = Object.Instantiate(prefab, transform.parent, false);
                go.transform.localPosition = transform.localPosition;
                go.transform.localRotation = transform.localRotation;
                go.transform.localScale = transform.localScale;
                go.SetActive(true);
            }
            catch (Exception ex)
            {
                QuickLogger.Error("SpawnPrefabByClassID failed: " + ex.Message);
            }'''
    old_class = '''            DeferredSpawner.Task deferredTask =
 FcsLegacy.Invoke(DeferredSpawner.instance, "InstantiateAsync", prefab, transform.localPosition, transform.localRotation, true);
            yield return deferredTask;
            GameObject result = FcsLegacy.Get(deferredTask, "result");
            FcsLegacy.Invoke(DeferredSpawner.instance, "ReturnTask", deferredTask);
            result.transform.SetParent(transform.parent, false);
            result.transform.localScale = transform.localScale;
            result.SetActive(true);'''
    spawn_helper = SRC / "FCS_AlterraHub" / "Helpers" / "SpawnHelper.cs"
    patch(spawn_helper, [(old_sync, helper_sync), (old_pos, helper_pos), (old_class, helper_class)],
          "SpawnHelper.cs synchronous spawn")

    # ---- 3. language dictionaries -------------------------------------------
    for project in ("FCS_AlterraHub", "FCS_HomeSolutions"):
        for folder in (SRC / project / "language", INJECT / project / "language"):
            folder.mkdir(parents=True, exist_ok=True)
            zh_path = folder / "Chinese (Simplified).json"
            en_path = folder / "English.json"
            zh = json.loads(zh_path.read_text(encoding="utf-8")) if zh_path.exists() else {}
            en = json.loads(en_path.read_text(encoding="utf-8")) if en_path.exists() else {}
            added = 0
            for key, value in ZH.items():
                if key not in zh or zh[key] == key:
                    zh[key] = value
                    added += 1
                en[key] = key
            zh_path.write_text(json.dumps(zh, ensure_ascii=False, indent=2, sort_keys=True) + "\n",
                               encoding="utf-8")
            en_path.write_text(json.dumps(en, ensure_ascii=False, indent=2, sort_keys=True) + "\n",
                               encoding="utf-8")
            print(f"{project}/{folder.parent.name}: {len(zh)} entries (+{added} new)")

    print("round 6 patches applied")


if __name__ == "__main__":
    main()
