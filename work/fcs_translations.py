"""Authoritative English -> Simplified Chinese dictionary for the FCS pilot.

This is the SINGLE source of truth for all localized text.  The build writes it
into language/Chinese (Simplified).json + language/English.json for each plugin.
No Chinese string is allowed in the C# sources: every player-facing label must
be an English key resolved through FcsLocalization at runtime.
"""

# Screenshots reported by the tester, plus world-space station screens.
SCREEN = {
    "Alterra Ore Consumer": "Alterra 矿石消耗机",
    "Further electrical boxes in need of repair {0}/{1}": "还需修复 {0}/{1} 个电气箱",
    "Error: Please repair all electrical boxes {0}/{1} and enter 4 digit pin":
        "错误：请修复全部电气箱（{0}/{1}）并输入 4 位密码",
    "ERROR : Power Restore of AlterraHub Station in Progress":
        "错误：AlterraHub 工作站电力恢复中",
    "Power Restore of AlterraHub Station in Progress": "AlterraHub 工作站电力恢复中",
    "ERROR : Power Restore of AlterraHub Station in Progress.": "错误：AlterraHub 工作站电力恢复中",
    "Online": "在线",
    "Offline": "离线",
    "online": "在线",
    "offline": "离线",
    "Connected": "已连接",
    "System OK": "系统正常",
    "System Activated": "系统已激活",
    "Emergency Mode": "紧急模式",
    "NO POWER SYSTEM IN EMERGENCY MODE": "无电力，系统处于紧急模式",
    "POWERED OFF": "电源关闭",
    "INSUFFICIENT POWER": "电力不足",
    "Power State:": "电力状态：",
    "Generator offline please replace powercells. Amount need {0}/5":
        "发电机离线，请更换电池。需要 {0}/5",
    "No Power.Please check generator": "无电力，请检查发电机",
    "File/Directory is Corrupted": "文件/目录已损坏",
    "Connection to station failed! Please visit the AlterraHub Fabrication Facility for assistance.":
        "连接工作站失败！请前往 AlterraHub 制造站获取帮助。",
    "Connection to station failed! Please visit the AlterraHub Station for assistance.":
        "连接工作站失败！请前往 AlterraHub 工作站获取帮助。",
    "Error-404": "错误-404",
    "Enter Passcode": "输入密码",
    "Enter Passcode...": "输入密码…",
    "Station Port": "工作站端口",
}

# TechType display names and PDA descriptions (const Friendly/Description).
ITEMS = {
    "FCS Kit": "FCS 工具包",
    "A Kit for FCS items": "FCS 物品安装工具包",
    "Alterra Debit Card": "Alterra 借记卡",
    "This card lets you access your Alterra Account. You must have this card with you to make Alterra Hub purchases.":
        "使用此卡访问您的 Alterra 账户。进行 Alterra Hub 购物时必须随身携带。",
    "AlterraHub Depot": "AlterraHub 仓库",
    "Holds delivered AlterraHub Orders for pickup.": "存放已送达的 AlterraHub 订单，供您领取。",
    "Transport Drone Terminal": "无人运输机终端",
    "Receives Transport Drones to transfer items to and from the AlterraHub Depot.":
        "接收无人运输机，在 AlterraHub 仓库之间运送物品。",
    "AlterraHub Station": "AlterraHub 工作站",
    " Turns your ores into credits to use at the Alterra Hub. The Ore Consumer is always very hungry: keep it well fed.":
        "将矿石兑换为可在 Alterra Hub 使用的积分。矿石消耗机总是很饿，请持续投喂。",
    "Patreon Statue": "赞助者纪念像",
    "A 'Thank You' from FCStudios listing the names of Patreon Supporters.":
        "来自 FCStudios 的致谢，铭刻所有 Patreon 赞助者的名字。",
    "A ‘Thank You’ from FCStudios listing the names of Patreon Supporters.":
        "来自 FCStudios 的致谢，铭刻所有 Patreon 赞助者的名字。",
    "Observation Tank": "观察缸",
    "Wide Floor Cabinet": "宽型地柜",
    "Medium Vertical Cabinet": "中型立柜",
    "Tall Vertical Cabinet": "高型立柜",
    "Crew Locker": "船员储物柜",
    "A stylish furniture piece for storage and decoration": "兼具收纳与装饰的时尚家具",
    "Display Board": "信息展示板",
    "Get information about your base with these lovely overhead displays.":
        "通过漂亮的顶置显示屏了解基地信息。",
    "Elevator": "电梯",
    "Get from one elevation to the next with ease. Even bring your PRAWN suit along so you don’t get lonely.":
        "轻松往返不同楼层，甚至可以带上你的海虾号机甲作伴。",
    "Fire Extinguisher Refueler": "灭火器充装器",
    "Hologram Poster": "全息海报",
    "Wall mounted holographic poster frame.": "壁挂式全息海报框。",
    "Jukebox": "点唱机",
    "Jukebox Speaker": "点唱机音箱",
    "Jukebox Sub Woofer": "点唱机低音炮",
    "Mini Filter & Fountain": "迷你滤水饮水机",
    "Small, wall-mounted water filtration system for your base or cyclops":
        "适用于基地或独眼巨人号的壁挂式小型滤水系统",
    "Neon Planter": "霓虹花盆",
    "Indoor planter to grow your favorite things": "室内花盆，可种植你喜爱的植物",
    "Paint Can": "油漆罐",
    "Plug into your Paint Tool to color FCStudios Appliances, Furniture, Machines, and LED Lights":
        "装入喷漆工具，为 FCStudios 家电、家具、机器与 LED 灯上色",
    "Alterra Paint Tool": "Alterra 喷漆工具",
    "Peeper Lounge Bar": "泡泡鱼休闲吧台",
    "MrSpicy Chips": "麻辣先生薯片",
    "Z1 Snacks": "Z1 零食",
    "Alterra Nutrient Pouch": "Alterra 营养包",
    "MrSpicy Pop": "麻辣先生汽水",
    "Extra Hot Coffee": "特浓热咖啡",
    "FCS Orange Soda": "FCS 橙味汽水",
    "FCS Blue Soda": "FCS 蓝味汽水",
    "Cabinet T.V Stand": "电视柜",
    "Quantum Power Bank Charger": "量子电池充电器",
    "Charge your Quantum Power Banks with raw power and those extra ion cubes you have laying around.":
        "用电力和多余的离子立方体为量子电池充电。",
    "Quantum Teleporter Vehicle Pad": "量子传送载具平台",
    "Creates a Quantum Teleportation destination when teleporting a vehicle via the FCStudios PDA.":
        "通过 FCStudios PDA 传送载具时，创建一个量子传送目的地。",
    "Quantum Teleporter": "量子传送器",
    "Neon Bar Stool": "霓虹吧台凳",
    "Companion seating for the Peeper Lounge. Seatbelt not included.":
        "泡泡鱼休闲吧的配套座椅（不含安全带）。",
    "Hatch Stairway": "舱口楼梯",
    "Convenient stairs to help you get to the high hatches. Build on a hatch and watch me grow.":
        "便捷楼梯，帮你到达高处的舱口。建在舱口上即可自动延伸。",
    "Cook a simple meal or an entire banquet": "烹饪简餐或一整桌盛宴",
    "Don’t put butt on the floor, put it on this comfy people-shelf!":
        "别坐地板了，坐到这张舒适的沙发上吧！",
    "Recycle your trash and get your resources back": "回收垃圾，取回资源",
    "Recycler": "回收机",
    "Refrigeration unit for perishable food and cool, refreshing water.":
        "冷藏易腐食物并提供清凉饮用水的制冷装置。",
    "Seabreeze": "海风",
    "Shower": "淋浴间",
    "A shower for convenient hygiene.": "方便清洁的淋浴间。",
    "Sink": "洗手池",
    "A Sink for convenient hygiene.": "方便清洁的洗手池。",
    "Sofa 1": "沙发 1",
    "Sofa 2": "沙发 2",
    "Sofa 3": "沙发 3",
    "Stove": "炉灶",
    "Toilet": "马桶",
    "A simple toilet for convenient hygiene. (Privacy not included)":
        "方便清洁的简易马桶（不含隐私隔板）。",
    "Trash Receptacle": "垃圾桶",
    "Use the Trash Receptacle to quickly send your trash to the recycler from the inside of your base":
        "在基地内部用垃圾桶快速将垃圾送入回收机",
    "Teleport to other Quantum Teleporter units inside your base or to an entirely different base.":
        "传送到基地内的其他量子传送器，或传送到另一个基地。",
    "Home Solutions": "家居方案",
    "Life Solutions": "生命维持方案",
    "Energy Solutions": "能源方案",
    "Production Solutions": "生产方案",
    "Storage Solutions": "储存方案",
    "Vehicle Solutions": "载具方案",
    "Misc": "杂项",
    "N/A": "无",
}

# Runtime messages / hand-hover / voice subtitles / message boxes.
RUNTIME = {
    "Further electrical boxes in need of repair": "还需修复的电气箱",
    "Further electrical boxes in need of repair {0}/{1}": "还需修复 {0}/{1} 个电气箱",
    "Changed Processing speed": "已更改加工速度",
    "FCS PDA Unlocked": "FCS PDA 已解锁",
    "FCS PDA locked": "FCS PDA 已锁定",
    "Account has been reset": "账户已重置",
    "I don't have any color changing abilities": "此设备不支持变色",
    "The FCSStation cannot be found please contact FCSStudios for help with this issue. Order will be sent to your inventory":
        "找不到 FCS 工作站，请联系 FCStudios 解决此问题。订单物品将直接放入您的背包",
    "Failed to find any Hub Depots giving a refund.": "未找到任何 Hub 仓库，正在退款。",
    "Your order has been refunded. Please report to FCStudios": "您的订单已退款，请向 FCStudios 反馈",
    "Order was null when offloading.": "卸货时订单为空。",
    "Port has a transport inbound please wait until delivery is complete": "有运输机正在接近，请等待送达完成",
    "Depot Not Built At Base": "基地未建造仓库",
    "Ready": "就绪",
    "Not enough credit": "积分不足",
    "Please disable Night Sensor.": "请关闭夜间传感器。",
    "Please add a raw fish to process.": "请放入一条生鱼进行加工。",
    "Please add more salt to start curing.": "请加入更多盐以开始腌制。",
    "This teleporter is not Operational.": "该传送器未运行。",
    "Cannot teleport to the same base.": "不能传送到同一基地。",
    "Teleport SuccessFull": "传送成功",
    "Power bank doesn't have enough power for teleporting": "电池电量不足以进行传送",
    "Requires a Quantum Power Bank on person": "需要随身携带量子电池",
    "Destination:": "目的地：",
    "No Power Please check generator": "无电力，请检查发电机",
    "解除禁用": "解除禁用",
    "禁用": "禁用",
    "音量级别: {0}%": "音量级别：{0}%",
    "点击: {0}": "点击：{0}",
    "Unmute": "解除静音",
    "Mute": "静音",
    "Volume Level: {0}%": "音量级别：{0}%",
    "Click: {0}": "点击：{0}",
}

# uGUI Text baked into AssetBundle prefabs (world-space screens + PDA).
BUNDLE = {
    "(Tab) Press to view": "（Tab）按下查看",
    "0 Bottles": "0 瓶",
    "0/0 Items": "0/0 件物品",
    "Account Balance:": "账户余额：",
    "Account Creation": "创建账户",
    "Add Videos": "添加视频",
    "Add new floor (Maximum floors: 20)": "添加新楼层（最多 20 层）",
    "AlterraHub Depot Selection": "AlterraHub 仓库选择",
    "Amount:": "数量：",
    "Base Name :": "基地名称：",
    "Base Selection": "基地选择",
    "Blue Prints": "蓝图",
    "Cart Amount: 0": "购物车数量：0",
    "Cart Total: 0": "购物车总计：0",
    "Changes to speed slider, will take affect  after current ore is processed.":
        "速度滑块的更改将在当前矿石加工完成后生效。",
    "Choose Destination": "选择目的地",
    "Click to add Ion Cube and Quantum Power Bank": "点击放入离子立方体和量子电池",
    "Color Picker": "颜色选择器",
    "Connection to station failed! Please visit the AlterraHub Station for assistance.":
        "连接工作站失败！请前往 AlterraHub 工作站获取帮助。",
    "Current Base : N/A": "当前基地：无",
    "Custom Name": "自定义名称",
    "Debt Payment": "偿还欠款",
    "Debt:": "欠款：",
    "Destination:": "目的地：",
    "Elevator Speed": "电梯速度",
    "Emergency Mode": "紧急模式",
    "Enable Railings": "启用栏杆",
    "Enter Full Name...": "输入全名…",
    "Enter Passcode...": "输入密码…",
    "Enter amount to repay...": "输入还款金额…",
    "Enter password...": "输入密码…",
    "Enter pin number...": "输入 PIN 码…",
    "Enter username...": "输入用户名…",
    "Error: Please repair all electrical boxes 0/6 and enter 4 digit pin":
        "错误：请修复全部电气箱（0/6）并输入 4 位密码",
    "Full Name:": "全名：",
    "Generator offline please replace powercells. Amount need 0/5":
        "发电机离线，请更换电池。需要 0/5",
    "Go to floor": "前往楼层",
    "Initiate Teleportation?": "启动传送？",
    "Introduction to Alterra Hub": "Alterra Hub 介绍",
    "Local Network": "本地网络",
    "Music List": "音乐列表",
    "New Balance:": "新余额：",
    "No videos found!": "未找到视频！",
    "Order Number:": "订单编号：",
    "Ore Consumer": "矿石消耗机",
    "Ore Value: 10000": "矿石价值：10000",
    "Password:": "密码：",
    "Peeper Lounge Bar": "泡泡鱼休闲吧台",
    "Pin Number (4 Digits):": "PIN 码（4 位）：",
    "Please add videos in the /Assets/Videos directory or click add media button.":
        "请将视频放入 /Assets/Videos 目录，或点击添加媒体按钮。",
    "Please select one of the buttons below.": "请选择下方任一按钮。",
    "Power Usage Per Second :": "每秒耗电：",
    "Power Usage: 1000": "耗电量：1000",
    "Processing: Copper": "加工中：铜",
    "Select the template to use on the curtain.": "选择要用于窗帘的模板。",
    "Shipment Tracker": "货运追踪",
    "Storage: (100/100)": "储存：（100/100）",
    "Teleport Locations": "传送地点",
    "Teleport Power Requirement: Local (150) / Global (1500)": "传送耗电：本地（150）/ 全局（1500）",
    "Time Left: 00 : 00": "剩余时间：00 : 00",
    "Total: 20000": "总计：20000",
    "Update Template": "更新模板",
    "UserName:": "用户名：",
    "Warning this device may cause nausea from the vibrations.": "警告：本设备的震动可能引起眩晕。",
    "Unit Above Water\nCannot Operate.": "设备位于水面之上\n无法运行。",
    "NO POWER SYSTEM IN EMERGENCY MODE": "无电力，系统处于紧急模式",
    "Further electrical boxes in need of repair 2/5": "还需修复 2/5 个电气箱",
    "Further electrical boxes in need of repair 3/5": "还需修复 3/5 个电气箱",
}

EXTRA = {}

# Voice-notification subtitles and long player-facing sentences.
VOICE = {
    "Hello! My name is Ava, I am your personal assistant embedded in your FCStudios PDA. I have established a connection to the nearest AlterraHub Fabricator Station. Alterra Universal Transponder is unable to establish a connection to an Authorized Alterra Network. AlterraHub now running in Autonomous Mode. Alternate instructions have been loaded to this PDA.":
        "你好！我是 Ava，FCStudios PDA 内置的个人助理。已连接到最近的 AlterraHub 制造站。Alterra 通用应答器无法连接授权网络，AlterraHub 现以自主模式运行，备用指令已载入本 PDA。",
    "Please create a temporary AlterraHub account. This temporary account is needed because the Alterra Universal Transponder is unable to establish a connection to an Authorized Alterra Network. This temporary account will let you accumulate Alterra Credits and order goods and services from AlterraHub. Don't worry, your temporary account will be merged with your official Alterra Account when in range of an Authorized Alterra Network.":
        "请创建一个临时 AlterraHub 账户。由于 Alterra 通用应答器无法连接授权网络，需要此临时账户来累积 Alterra 积分并订购商品与服务。别担心，进入授权网络范围后临时账户会与正式账户合并。",
    "Thank you for creating a temporary Alterra Account. You can now order goods and services from enabled AlterraHub Catalogs. Ores deposited in an Alterra Ore Consumer will add credits to your account. The Alterra Depot holds your deliveries for pickup so a convenient location is preferable. The Alterra Transport Drone Terminal recharges the Transport Drone while it delivers your order. Please route base traffic accordingly. Please contact your Project Supervisor if any of these items are not available. For more information on these devices, please see the AlterraHub Encyclopedia on the FCStudios PDA.":
        "感谢您创建临时 Alterra 账户。现在可以从已启用的 AlterraHub 目录订购商品与服务。投入矿石消耗机的矿石会转换为积分；Alterra 仓库用于存放送达的货物，请放在方便取用的位置；无人运输机终端会在送货时为运输机充电，请据此规划基地动线。若上述设备不可用，请联系项目主管。更多说明请查阅 FCStudios PDA 中的 AlterraHub 百科。",
    "An Alterra Transport Drone Terminal and Alterra Depot are necessary for orders to be delivered. Please notify your Project Supervisor.":
        "订单送达需要无人运输机终端和 Alterra 仓库，请通知您的项目主管。",
    "To complete your account creation, you need at least one slot to receive your debit card. Please try again once one inventory slot is available in your inventory.":
        "要完成账户创建，您至少需要一个背包空格来接收借记卡。请腾出空格后重试。",
}
EXTRA.update(VOICE)


# PDA baked button captions and TechType ClassIDs (ClassIDs are the Nautilus
# language keys; without them the game shows the raw identifier).
PDA_EXTRA = {
    "CREATE ACCOUNT": "创建账户",
    "PAY DEBT": "偿还欠款",
    "AUTOMATIC DEBT DEDUCTION": "自动扣除欠款",
    "CREATE NEW CARD": "申请新卡",
    "REQUEST NEW CARD": "申请新卡",
    "ACCOUNT": "账户",
    "OK": "确定",
    "AlterraTransportDrone": "阿尔特拉无人运输机",
    "FCSDataBox": "FCS 数据盒",
    "AlterraHubDepot": "AlterraHub 仓库",
    "OreConsumer": "矿石消耗机",
    "DronePortPad": "无人机停机坪",
    "AlterraHubStation": "AlterraHub 工作站",
    "AlterraDebitCard": "Alterra 借记卡",
    "AlterraKit": "Alterra 工具包",
}
EXTRA.update(PDA_EXTRA)

for group in (SCREEN, ITEMS, RUNTIME, BUNDLE):
    EXTRA.update(group)


# Round 12: storefront labels, destination rows, door signs and item
# descriptions reported in the tester's screenshots.
R12_SCREENSHOTS = {
    'PURCHASE': '购买',
    'PURCHASE & EXIT': '购买并退出',
    'BUY ALL': '全部购买',
    'TOTAL:': '总计：',
    'Returns': '退货',
    'RETURN': '退货',
    'RETURN ALL': '全部退货',
    'Select Destination': '选择目的地',
    'Destination:': '目的地：',
    'FCS_AlterraHub': 'FCS 阿尔特拉中心',
    'STAFF LOUNGE': '员工休息室',
    'GENERATOR ROOM': '发电机房',
    'FABRICATOR ROOM': '制造室',
    'Name:': '名称：',
    'Status:': '状态：',
    'Name: {0}\nStatus: {1}': '名称：{0}\n状态：{1}',
    'Full': '已满',
    'Empty': '空',
    'PICK AVAILABLE': '可领取',
    'EMPTY': '空',
    'Ready': '就绪',
    'Depot Not Built At Base': '本基地尚未建造提货站',
    'AlterraHub Depot': 'AlterraHub 提货站',
    'AlterraHub Drone Port': 'AlterraHub 无人机停机坪',
    'Turns your ores into credits to use at the Alterra Hub. The Ore Consumer is always very hungry; keep it well fed.': '将矿石兑换为可在 Alterra Hub 使用的积分。矿石消耗机总是很饿，请记得持续投喂。',
    'Turns your ores into credits to use at the Alterra Hub. The Ore Consumer is always very hungry: keep it well fed.': '将矿石兑换为可在 Alterra Hub 使用的积分。矿石消耗机总是很饿，请记得持续投喂。',
    'Energy source for away-from-base Quantum Teleportation via the FCStudios PDA. Holds enough energy for 2 personal or 1 vehicle Teleport.': '通过 FCStudios PDA 进行基地外量子传送的能源。所储能量足够进行 2 次个人传送或 1 次载具传送。',
    'Change the color of Primary and Secondary surfaces, and LED lights (requires Paint Can). Only suitable for Alterra FCStudios products.': '更改主色与副色表面以及 LED 灯的颜色（需要油漆罐）。仅适用于 Alterra FCStudios 产品。',
    'This card lets you access your Alterra Account. You must have this card with you to make Alterra Hub purchases.': '使用此卡访问您的 Alterra 账户。进行 Alterra Hub 购物时必须随身携带此卡。',
    'Plug into your Paint Tool to color FCStudios Appliances, Furniture, Machines, and LED Lights': '装入喷漆工具，为 FCStudios 家电、家具、机器与 LED 灯上色。',
    'Receives Transport Drones to transfer items to and from the AlterraHub Depot.': '接收无人运输机，在 AlterraHub 仓库之间运送物品。',
    'Holds delivered AlterraHub Orders for pickup.': '存放已送达的 AlterraHub 订单，供您领取。',
}
EXTRA.update(R12_SCREENSHOTS)

# Normalize keys: exact lookups must not depend on stray whitespace.
for _k in list(EXTRA):
    _clean = _k.strip()
    if _clean and _clean != _k:
        EXTRA[_clean] = EXTRA.pop(_k)


# Round 13: Ore Consumer HUD, base-selection dialog, and vanilla
# tooltip captions reported by the tester.
R13_SCREENSHOTS = {
    'Ore Consumer': '矿石消耗机',
    'ADD ORES': '添加矿石',
    'CLOSE': '关闭',
    'Speed': '速度',
    'Low': '低',
    'Medium': '中',
    'High': '高',
    'Normal': '正常',
    'VeryLow': '极低',
    'VeryHigh': '极高',
    'Changes to speed slider, will take affect  after current ore is processed.': '更改速度滑块将在当前矿石处理完成后生效。',
    'Changes to speed slider, will take affect after current ore is processed.': '更改速度滑块将在当前矿石处理完成后生效。',
    'Warning this device may cause nausea from the vibrations.': '警告：本设备的震动可能引起眩晕。',
    'EMPTY': '空',
    'DONE': '完成',
    'Base Selection': '基地选择',
    'This card lets you access your Alterra Account. You must have this card with you to make Alterra Hub purchases.': '使用此卡访问您的 Alterra 账户。进行 Alterra Hub 购物时必须随身携带此卡。',
    'Holds delivered AlterraHub Orders for pickup.': '存放已送达的 AlterraHub 订单，供您领取。',
    'Receives Transport Drones to transfer items to and from the AlterraHub Depot.': '接收无人运输机，在 AlterraHub 仓库之间运送物品。',
    'FCS_AlterraHub': 'FCS 阿尔特拉中心',
    'Depot Not Built At Base': '本基地尚未建造提货站',
}
EXTRA.update(R13_SCREENSHOTS)


# Round 17: in-game drone port renaming.
R17_RENAME = {
    'Rename Drone Port': '重命名无人机停机坪',
    'Save': '保存',
    'Move closer to rename': '靠近一些才能重命名',
}
EXTRA.update(R17_RENAME)


# Round 18: delivery destination hints.
R18_DESTINATION = {
    "Please select a destination for your items to be transferred to. You must have an AlterraHub Depot at a base.":
        "请为您的物品选择一个目的地。您的基地里必须有一个 AlterraHub 仓库（提货站）和无人机停机坪。",
    "Station ports cannot receive deliveries. Build a drone pad on the same base as your depot.":
        "工作站自带的停机坪不能作为送货目的地。请在提货站所在基地建造一个无人机停机坪。",
}
EXTRA.update(R18_DESTINATION)


# Round 19: ping manager entries (PingManager prints "Ping<EnumName> - <label>").
R19_PINGS = {
    "PingStation": "制造站",
    "PingAlterraTransportDrone": "运输无人机",
}
EXTRA.update(R19_PINGS)


# Round 20: kit tooltips are composed at runtime from the device name.
R20_KITS = {
    "Trash Receptacle Kit": "垃圾桶组件",
    "A kit that allows you to build one Trash Receptacle Unit": "用于建造一台「垃圾桶」的组件",
    # Templates used by FcsLocalization.LocalizeKit for every other kit.
    "{0} Kit": "{0}组件",
    "A kit that allows you to build one {0} Unit": "用于建造一台「{0}」的组件",
}
EXTRA.update(R20_KITS)


# Round 21: screenshots from the SeaBreeze / fountain / QT dialogs, plus a few
# short keys that an earlier bulk import had shifted onto the wrong text.
R21_SCREENSHOTS = {
    "SeaBreeze Receptacle": "海风储物柜",
    "All rotten food will be moved here": "所有腐烂食物都会被移到这里",
    "Keep your habitat safe! Holds and recharges Fire Extinguishers. Wall-mounted.":
        "守护您的基地！可存放并为灭火器充能，支持壁挂安装。",
    "Add to SeaBreeze": "存入海风储物柜",
    "Open Seabreeze": "打开海风储物柜",
    "Add items to the seabreeze": "向海风储物柜添加物品",
    "Edit Seabreeze Name": "修改海风储物柜名称",
    "SeaBreeze is full and cannot add anymore items.": "海风储物柜已满，无法继续添加物品。",
    "Food items allowed only.": "只允许存放食品。",
    "SeaBreeze is not empty cannot destroy!.": "海风储物柜非空，无法销毁！",
    "FCS Tech Workbench Mod not found please install.": "未找到 FCS 技术工作台模组，请先安装。",
    "Take {0}": "取出 {0}",
    # Short labels that were mis-mapped by the earlier import.
    "Insufficient power": "电力不足",
    "Food Items": "食品",
    "Water Items": "饮品",
    "Trash": "垃圾",
    "Item/s": "物品",
    "Home": "主页",
    "Power Button": "电源按钮",
    "Station": "工作站",
    "Bulk": "批量",
    "POWERED OFF": "电源关闭",
}
EXTRA.update(R21_SCREENSHOTS)

R21_PING = {
    "AlterraHub Fabrication Facility": "阿尔特拉Hub工作站",
}
EXTRA.update(R21_PING)


# Round 24: Peeper Lounge Bar food descriptions, display board labels,
# biome names and the wall TV / fountain strings.
R24_FOOD = {
    'Your taste buds will be screaming in delight from the very first bite of MrSpicy Chips. Get energized for the big project or running for your life on an alien planet, or celebrate your victories over even the most mundane tasks with MrSpicy Chips: an adventure in every bag.': '从咬下第一口麻辣先生薯片开始，你的味蕾就会欢呼雀跃。无论是为重大工程补充能量、在外星上逃命，还是庆祝你完成了最平凡的小事，麻辣先生薯片都是最佳伙伴：每一袋都是一场冒险。',
    'A Countdown to flavor and adventuring, Z1 Snacks bring out your inner intrepid adventurer. Whether you’re running toward adventure or running away because you found it, Z1 Snacks are the ideal compliment. Perfect taste on Z3...Z2...Z1 Snacks!': 'Z1 零食带你倒数，进入风味与冒险的世界，唤醒你内心的探险家。无论你正奔向冒险，还是因为发现了冒险而掉头就跑，Z1 零食都是完美搭档。Z3……Z2……Z1，美味倒数！',
    'Packed with more nutrients than a momma marsupial could provide. (It’s even tastier than the packaging it comes in!)': '营养含量比袋鼠妈妈的育儿袋还丰富。（连包装袋都比它更好吃！）',
    'Wake up those taste buds and the rest of you too. A delicious compliment MrSpicy chips -- IF you’re brave enough -- Spicy Pop packs a crate full of flavor in every bottle. Made with zero caffeine because who could take a nap with all that flavor on your tongue!': '唤醒味蕾，也唤醒你自己。作为麻辣先生薯片的绝佳搭档——前提是你够胆——麻辣汽水每一瓶都装满风味。零咖啡因配方，毕竟满嘴都是味道，谁还睡得着？',
    'Whether you’re chilled to the bone and about to die from arctic winds or just keep getting distracted by co-workers, Alterra Extra Hot Coffee will keep you going with rich taste, deep flavor, and always the right amount of cream, sugar, salt, hot chili sauce, bacon, or...whatever makes coffee great:  Alterra knows and Alterra delivers.': '无论你是被极寒风冻到骨头里、命悬一线，还是只是被同事不停打断，Alterra 特浓热咖啡都能用浓郁的口感和深厚的风味让你继续前进——奶油、糖、盐、辣酱、培根，或者任何让咖啡更棒的东西，分量总是刚刚好：Alterra 懂你，Alterra 送到。',
    'Ah, the simple, joyful flavor of True-Natural synthetic oranges and a little carbon-dioxide. A simple and delicious soda to sparkle the tongue and enjoy youthful memories.': '啊，纯天然合成橙子加上一点点二氧化碳，就是这份简单快乐的味道。一瓶清爽好喝的汽水，让舌尖冒泡，也让青春的回忆重现。',
    'Always a unique flavor, this special whiskey is created from uniquely local ingredients for the perfect taste of your far-away place. Specially tailored for alcoholic effects on peepers; please do not give Peeper Whiskey to underage peepers.': '风味始终独特：这款特制威士忌只用当地特有原料酿造，只为还原你远方家乡的味道。专为大眼睛鱼的酒精效果调制；请勿让未成年大眼睛鱼饮用。',
    'An aged whisky made by a single distillery using only malted barley and water, with a complex and mellow flavor. Perfect for taking the edge off a rough day.  (Dealcoholized for your comfort and convenience and reduced chance of hangover)': '由单一蒸馏厂只用发芽大麦和水陈酿而成的威士忌，风味复杂而醇厚，最适合在艰难的一天后放松一下。（为你的舒适与方便已去除酒精，并降低宿醉概率。）',
    'Freshly roasted and ground coffee beans, packed in argon gas, and three-fold wrapped in foil. You’ll swear you were standing next to the roaster when you breathe in the heady aroma of perfectly roasted coffee beans.': '新鲜烘焙并研磨的咖啡豆，充入氩气，三层铝箔包装。当你吸入完美烘焙咖啡豆的浓郁香气时，一定会以为自己就站在烘焙机旁。',
    'Peeper Balls, Caroline style. Ingredients: Sugar, Gum Base, Carolina Reaper Peppers, Balls of Peeper (make of that what you will), Carnauba Wax, Corn Starch, Artificial Flavors and Colors. Scoville Heat Units: ERRNumericOverflow.': '卡罗莱纳风味大眼睛鱼丸。配料：糖、胶基、卡罗莱纳死神辣椒、大眼睛鱼丸（怎么做的随你想）、巴西棕榈蜡、玉米淀粉、人工香料与色素。斯科维尔辣度单位：数值溢出。',
    'Coffee… Delicious, sumptuous coffee. Proof Alterra Corporation  loves us and wants us to be happy.': '咖啡……美味又奢华的咖啡。这是 Alterra 公司爱我们、希望我们快乐的明证。',
    'Coffee… Delicious, sumptuous coffee. Proof FCStudios loves us and wants us to be happy.': '咖啡……美味又奢华的咖啡。这是 FCStudios 爱我们、希望我们快乐的明证。',
    'Coffee… Delicious, sumptuous coffee. Proof MrSpicy loves us and wants us to be happy.': '咖啡……美味又奢华的咖啡。这是麻辣先生爱我们、希望我们快乐的明证。',
    'Coffee… Delicious, sumptuous coffee. Proof Z1 Gaming  loves us and wants us to be happy.': '咖啡……美味又奢华的咖啡。这是 Z1 Gaming 爱我们、希望我们快乐的明证。',
    'Coffee… Delicious, sumptuous coffee. Proof Monkia CinnyRoll loves us and wants us to be happy.': '咖啡……美味又奢华的咖啡。这是 Monika CinnyRoll 爱我们、希望我们快乐的明证。',
    'Delicious, sumptuous coffee. Proof Alterra Corporation loves us and wants us to be happy.': '美味又奢华的咖啡。这是 Alterra 公司爱我们、希望我们快乐的明证。',
    'Delicious, sumptuous coffee. Proof the Alterra omniLounge Artificial Intelligence loves us and wants us to be happy.': '美味又奢华的咖啡。这是 Alterra omniLounge 人工智能爱我们、希望我们快乐的明证。',
}
EXTRA.update(R24_FOOD)

R24_UI = {
    'TIME': '时间',
    'HULL STRENGTH': '基地强度',
    'TEMPERATURE': '温度',
    'BIOME': '地区',
    'CUSTOM TEXT': '自定义文字',
    'LOADING': '载入中',
    '<Unknown>': '未知',
    'AI-driven specialty food and drinks kiosk with small aquarium.': '由 AI 经营的特调餐饮吧台，附带小型水族箱。',
    'CragField': '峭壁原野',
    'SafeShallows': '安全浅滩',
    'KelpForest': '海藻林',
    'GrassyPlateaus': '草甸高原',
    'MushroomForest': '蘑菇森林',
    'JellyShroomCaves': '水母洞穴',
    'JellyShroomCave': '水母洞穴',
    'UnderwaterIslands': '水下群岛',
    'Mountains': '山脉',
    'Dunes': '沙丘',
    'BloodKelp': '血藻区',
    'BloodKelpNorth': '血藻区北部',
    'BloodKelpSouth': '血藻区南部',
    'SeaTreaderPath': '海踏者之路',
    'SparseReef': '稀疏礁区',
    'BulbZone': '灯泡灌木区',
    'GrandReef': '大礁',
    'LostRiver': '失落之河',
    'LavaZone': '熔岩区',
    'LavaLakes': '熔岩湖',
    'TreeCove': '树湾',
    'FloatingIslands': '浮岛',
    'CrashZone': '坠毁区',
    'CrashZoneMesas': '坠毁区台地',
    'Aurora': '极光号',
    'Precursor': '先驱者设施',
}
EXTRA.update(R24_UI)


# Round 25: storage container label shown in the world space UI.
R25_UI = {
    'Fire Extinguisher Receptacle': '灭火器挂架',
}
EXTRA.update(R25_UI)


# Round 26: elevator UI and floor names.
R26_ELEVATOR = {
    'Add new floor (Maximum floors: 20)': '添加新楼层（楼层上限：20）',
    'Elevator Speed': '电梯速度',
    'Enable Railings': '启用护栏',
    'Go to floor': '前往该层',
    'meters': '米',
    'Custom Floor': '自定义楼层',
    'Elevator Home': '底层',
}
EXTRA.update(R26_ELEVATOR)


# Round 27: elevator stop button.
R27_UI = {
    'Stop Elevator': '停止电梯',
}
EXTRA.update(R27_UI)


# Round 28: elevator pause label.
R28_UI = {
    'Pause Elevator': '暂停电梯',
}
EXTRA.update(R28_UI)


# Round 29: Energy Solutions tooltips (six tester screenshots) plus the rest of
# the catalog's display names / descriptions, so the next round of screenshots
# does not need another dictionary pass. Kit names are listed explicitly as a
# safety net; LocalizeKit also resolves them via the "{0} Kit" template.
R29_ENERGY = {
    # Alterra Gen
    'Alterra Gen': '阿尔特拉生物发电机',
    'Alterra Gen Kit': '阿尔特拉生物发电机组件',
    'Versatile bio-reactor holding 9 biological items of any size, suitable for interior and exterior use.':
        '多用途生物反应堆，可容纳 9 个任意尺寸的生物材料，室内外均可使用。',
    # Universal Charger
    'Universal Charger': '通用充电器',
    'Universal Charger Kit': '通用充电器组件',
    'Holds up to 10 Power Cells or 10 Batteries and recharges them when Base Power is plentiful':
        '最多可容纳 10 个动力电池或 10 个电池，基地电力充足时自动为其充电。',
    # PowerStorage
    'PowerStorage': '电力储存器',
    'PowerStorage Kit': '电力储存器组件',
    'Zero maintenance power backup. Stores energy when Base Power is plentiful, discharges energy when Base Power is low.':
        '免维护备用电源。基地电力充足时储存电能，电力不足时释放电能。',
    # Telepower Pylon
    'Telepower Pylon': '远程输电塔',
    'Telepower Pylon Kit': '远程输电塔组件',
    'With a Telepower Pylon, you can send or receive energy wirelessly across vast distances. Requires one to Send / Push and another to Receive / Pull.':
        '通过远程输电塔可跨远距离无线输送或接收电能。需要一台设为「发送／推送」，另一台设为「接收／拉取」。',
    'Telepower MK2 Upgrade': '远程输电塔 MK2 升级',
    'Allows you to upgrade your Telepower Pylon to the MK2 level which allows you to connect to 8 devices':
        '可将远程输电塔升级至 MK2，最多连接 8 台设备。',
    'Telepower MK3 Upgrade': '远程输电塔 MK3 升级',
    'Allows you to upgrade your Telepower Pylon to the MK3 level which allows you to connect to 10 devices':
        '可将远程输电塔升级至 MK3，最多连接 10 台设备。',
    # JetStream T242 (the shipped DLL has a double space after "adjusting";
    # both spellings must resolve).
    'JetStreamT242': '涡流 T242',
    'JetStreamT242 Kit': '涡流 T242组件',
    'The T242 turbine generates power from water currents, automatically adjusting  for optimal power generation. Note that some biomes may have stronger currents than others.':
        'T242 涡轮机利用水流发电，并自动调整至最佳发电效率。注意不同群系的水流强度有所不同。',
    'The T242 turbine generates power from water currents, automatically adjusting for optimal power generation. Note that some biomes may have stronger currents than others.':
        'T242 涡轮机利用水流发电，并自动调整至最佳发电效率。注意不同群系的水流强度有所不同。',
    # Alterra Solar Cluster
    'Alterra Solar Cluster': '阿尔特拉太阳能阵列',
    'Alterra Solar Cluster Kit': '阿尔特拉太阳能阵列组件',
    'The Alterra Solar Cluster is the latest in efficient photon conversion, giving you a reliable, maintenance free power source anywhere the sun goes.':
        '阿尔特拉太阳能阵列采用最新的高效光电转换技术，任何阳光可及之处都能提供可靠、免维护的电力。',
    # Bio Fuel
    'Bio Fuel': '生物燃料',
    'A tank of high-quality Bio Fuel, suitable for use in all Bioreactors.':
        '一罐高品质生物燃料，适用于所有生物反应堆。',
    # Wind Surfer family
    'Wind Surfer Operator': '风力发电场控制台',
    'Wind Surfer Operator Kit': '风力发电场控制台组件',
    'Build and control up to 15 WindSurfer turbines, broadcasting their power via integrated Telepower Pylon.':
        '最多可建造并控制 15 台风力涡轮机，并通过内置的远程输电塔输送电力。',
    'Wind Surfer': '风力涡轮机平台',
    'Wind Surfer Kit': '风力涡轮机平台组件',
    'Wind turbine floating platform, built with Operator.':
        '浮动式风力涡轮机平台，需通过控制台建造。',
    'Wind Surfer Platform': '风力平台底座',
    'Wind Surfer Platform Kit': '风力平台底座组件',
    ' Floating platform, built with Operator.':
        '浮动平台，需通过控制台建造。',
}
EXTRA.update(R29_ENERGY)


# Round 30: Universal Charger screen (world-space UI baked into the prefab).
R30_ENERGY_SCREEN = {
    'Charging mode:': '充电模式：',
    'Charging mode': '充电模式',
    'Click to add batteries.': '点击放入电池。',
    'Click to add battery.': '点击放入电池。',
    'Click to add power cells.': '点击放入动力电池。',
    'Click to remove batteries.': '点击取出电池。',
    'Click to remove power cells.': '点击取出动力电池。',
    'Batteries': '电池',
    'Power Cells': '动力电池',
}
EXTRA.update(R30_ENERGY_SCREEN)


# Round 31: Energy Solutions screens and controls (AlterraGen status screen,
# Telepower Pylon panel, JetStream / Solar Cluster hover and error messages).
R31_ENERGY_UI = {
    # AlterraGen screen
    'Power plant': '发电设备',
    'kW:': '千瓦：',
    'Battery Percentage:': '电池百分比：',
    'Breaker State:': '断路器状态：',
    'Items: {0} / {1}': '物品：{0} / {1}',
    'Items: {0}/{1}': '物品：{0}/{1}',
    'Items:': '物品：',
    'Open Dump Container': '打开倾倒容器',
    'UnitID: {0}': '单元编号：{0}',
    # Telepower Pylon panel
    'Push': '推送',
    'Pull': '拉取',
    'Mark: {0} | Frequency Slots: {1}/{2}': '型号：{0} | 频率槽位：{1}/{2}',
    'Frequency Slots:': '频率槽位：',
    'Only Telepower Pylon Upgrade MK2 and MK3 Allowed.': '仅允许使用远程输电塔 MK2 / MK3 升级模块。',
    # Hover / interaction messages
    '{0} Information: (charge: {1}/{2}) | (production per minute: {3})':
        '{0} 信息：（电量：{1}/{2}）|（每分钟发电：{3}）',
    'WindSurfer {0} Information: (charge: {1}/{2}) | (production per minute: {3})':
        '风力涡轮机 {0} 信息：（电量：{1}/{2}）|（每分钟发电：{3}）',
    'Press {0} to Turn on / off Turbine. Current State {1}':
        '按 {0} 启动／关闭涡轮机。当前状态：{1}',
    '(sun: {0}% charge: {1} /{2}) (Power Generation Per Second: {3})':
        '（日照：{0}% 电量：{1}/{2}）（每秒发电：{3}）',
    'Only powercells are allowed.': '只允许放入动力电池。',
    'Please remove all powercells before trying to deconstruct.': '请先取出所有动力电池再拆解。',
    'Cannot switch mode because charger is not empty': '充电器非空，无法切换模式。',
    'Switch Charger Mode': '切换充电模式',
    'Changes the charger between charging powercells and batteries':
        '在动力电池与电池充电模式之间切换。',
    'Cannot operate out of water.': '无法在水面以上运行。',
    'Turbine cannot function  above 3 meters': '涡轮机无法在 3 米以上运行。',
    'Turbine cannot function above 3 meters': '涡轮机无法在 3 米以上运行。',
    'JetStreamT242 must be built on a base platform to operate. This is best for efficiency and stability.':
        '涡流 T242 必须建造在基地平台上才能运行，这样效率与稳定性最佳。',
    'Please remove all connections to in this pylon before deconstruction.':
        '拆解前请先断开该输电塔的所有连接。',
    'Please remove all connections to this pylon before switching to push mode.':
        '切换到推送模式前请先断开该输电塔的所有连接。',
    'Please remove all connections to this pylon before switching to pull mode.':
        '切换到拉取模式前请先断开该输电塔的所有连接。',
    'The maximum amount of connections have been reached. Please use an upgrade to get more slots.':
        '连接数量已达上限，请使用升级模块获取更多槽位。',
    'Select a Mode or Connect to another Pylon.': '请选择模式或连接另一座输电塔。',
    'Maximum platform allowance reached. No more platforms can be added.':
        '平台数量已达上限，无法再添加平台。',
    'Exit Panel': '退出面板',
    'Edit Panel': '编辑面板',
    'Station not found': '未找到工作站',
    'FCS PDA Unlocked': 'FCS 个人终端已解锁',
    'FCS PDA locked': 'FCS 个人终端已锁定',
    'Station power restored': '站点电力已恢复',
    # Door hover prompts (DoorController.OnHandHover). The old reflective
    # SetInteractText call never ran, so these keys were never needed before.
    'DoorInstructions': '门已锁定，请先用键盘输入密码',
    'OpenDoor': '开门',
    'CloseDoor': '关门',
    'Locked_Door': '门已锁定',
    'Sealed_Door': '密封门',
    'SealedInstructions': '需要使用激光切割器',
    'DoorInstructions_Keycard': '需要门禁卡',
    'DoorInstructions_Powercell': '需要接通电力',
    # Antenna activation screen states
    'All electrical boxes repaired. Enter the 4 digit pin and press Activate.':
        '电气箱已全部修复，请输入4位密码并点击激活',
    'Antenna activated. Unlock the remaining doors.':
        '天线已激活，请解锁其余门禁',

    # ===== Production Solutions（2026-11-22 移植） =====
    # --- 预制体 UI（从 bundle 的 m_Text 提取） ---
    'Amount...': '数量...',
    'Aquatic Plant Samples': '水生植物样本',
    'Assist Mode Enabled\n\nParent Crafter://nAA000': '协助模式已启用\n\n上级合成器:\nAA000',
    'Assist Settings:': '协助设置：',
    'Auto Crafters': '自动合成器',
    'Auto Crafter': '自动合成器',
    'Item Transceiver Settings': '物品收发器设置',
    # 量子电池充电器界面（预制体上的 Text 词条）
    'Start': '开始',
    'Power Usage Per Second': '每秒功率消耗',
    'QUANTUM POWER BANK CHARGER': '量子电池充电器',
    'Quantum Power Bank Charger': '量子电池充电器',
    'Pull from vehicles': '从载具中提取',
    'Change screen': '切换界面',
    'Go Back': '返回',
    'Add to blacklist': '加入黑名单',
    'OPEN': '打开',
    'Auto Crafter_Kit': '自动合成器组件',
    'Deep Driller Heavy Duty_Kit': '深钻井 重型组件',
    'Deep Driller Light Duty_Kit': '深钻井 轻型组件',
    'Hydroponic Harvester_Kit': '水培采集器组件',
    'Matter Analyzer_Kit': '物质分析仪组件',
    'Replicator_Kit': '复制机组件',
    'BEACON SETTINGS': '信标设置',
    'BIOME FILTERS': '生物群系过滤',
    'Beacon Name:': '信标名称：',
    'CANCEL': '取消',
    'CLOSE': '关闭',
    'CLOSE ASSIST SETTINGS': '关闭协助设置',
    'CLOSE DIALOG': '关闭对话框',
    'CRAFT': '制作',
    'Click to add lubricant from your inventory': '点击从背包添加润滑剂',
    'Continuous Operation': '连续运行',
    'Craft Amount:': '制作数量：',
    'Crafting modes': '制作模式',
    'Current Biome:': '当前生物群系：',
    'Current DNA Samples': '当前 DNA 样本',
    'DATABASE': '数据库',
    'DNA Samples Database': 'DNA 样本数据库',
    'DeepDriller - DD000': '深钻井 - DD000',
    'FILTER SETTINGS': '过滤设置',
    'Filter: N/A | Black List: N/A | Enabled Filters Count : N/A': '过滤: 无 | 黑名单: 无 | 已启用过滤器: 无',
    'Filter: N/A | Blacklist: N/A | Enabled Filters Count: N/A': '过滤: 无 | 黑名单: 无 | 已启用过滤器: 无',
    'INVENTORY': '库存',
    'In Inventory': '背包中',
    'Infinite Craft': '无限制作',
    'LUBRICANT RECEPTICAL': '润滑剂容器',
    'Land Plant Samples': '陆生植物样本',
    'MATTER ANALYZER': '物质分析仪',
    'Maintain': '维持',
    'Missing Items': '缺少材料',
    'OPTIONS PANEL': '选项面板',
    'OVERRIDES': '覆盖设置',
    'Ores Per Day:': '每日矿石量：',
    'Power Consumption': '电力消耗',
    'Power Usage Per Second :': '每秒耗电：',
    'REMOTE STORAGE SETTINGS': '远程存储设置',
    'Remote Storage Connections://n0': '远程存储连接:\n0',
    'Required Items': '所需物品',
    'SEARCH': '搜索',
    'Search for item...': '搜索物品...',
    'Select a command from the avaliable list to use.': '从可用列表中选择一个命令使用。',
    'Select crafters to assist.': '选择要协助的合成器。',
    'Select item to craft.': '选择要制作的物品。',
    'Tank Level': '储量',
    'This is a test message': '这是一条测试消息',
    'UNITID: DD000': '单元ID: DD000',
    'Unit Per Second :': '每秒产量：',
    'Updated Database....': '数据库已更新....',
    # --- 运行时语言键（AuxPatchers.GetLanguage） ---
    'Scan': '扫描',
    'HHBackButton': '返回',
    'HHBackButtonDesc': '返回上一页',
    'ToggleLight': '开关照明',
    'ToggleLightDesc': '切换设备照明',
    'PressKeyToOperate': '按 {0} 操作 {1}',
    'PowerUsagePerSecondFormat': '每秒耗电 {0}',
    'GenerationTimeFormat': '{0}',
    'MatterAnalyzerHasItems': '物质分析仪内还有物品',
    'PleaseClearReplicatorSlot': '请先清空复制机插槽',
    'PleaseClearHarvesterSlot': '请先清空采集器插槽',
    'NotBuildOnBase': '不能建造在基地上',
    'HarvesterSpeedToggle': '采集速度',
    'HarvesterSpeedToggleDesc': '切换水培采集器的采集速度',
    'HarvesterAddSample': '添加样本',
    'HarvesterAddSampleDesc': '将所选样本加入采集列表',
    'HarvesterDeleteSample': '删除样本',
    'HarvesterDeleteSampleDesc': '从采集列表移除所选样本',
    'AutocrafterItemIsBeingCrafted': '该物品正在制作中',
    'AutocrafterItemsOnBelt': '传送带上的物品',
    'AutocrafterStandbyTxt': '待机：{0}',
    'CannotSetStandByHasConnections': '无法设为待机：已与 {0} 建立连接',
    'ClearSlotLongPress': '长按清空插槽',
    'CraftAmount': '制作数量',
    'FilterPageInformation': '过滤: {0} | 黑名单: {1} | 已启用过滤器数: {2}',
    'AutocrafterHoverInformation': '自动合成器\n待机: {0} | 循环: {1} | 限量: {2} | 数量: {3}',
    # --- 设备与物品名 ---
    'Deep Driller Heavy Duty': '深钻井 重型',
    'Deep Driller Light Duty': '深钻井 轻型',
    'Deep Driller': '深钻井',
    'Hydroponic Harvester': '水培采集器',
    'Matter Analyzer': '物质分析仪',
    'Replicator': '复制机',
    'Sand Infused Glass': '沙熔玻璃',
    'SiO2. Pure fused sand glass.': 'SiO2。纯熔融沙玻璃。',
    # --- 深钻井升级模块 ---
    'Auto Shut Down At': '自动关机时间',
    'Auto Start Up At': '自动启动时间',
    'Connect To Base': '连接基地',
    'Max Ore Count': '最大矿石量',
    'Min Ore Count': '最小矿石量',
    'Silk Touch': '精准采集',
    # --- Production AuxPatchers（key 带 APS_ 前缀，与代码 LanguageDictionary 对齐） ---
    'APS_Scan': '扫描',
    'APS_Stop': '停止',
    'APS_PressKeyToOperate': '按 {0} 开启或关闭 {1}。',
    'APS_ToggleLight': '开关照明',
    'APS_ToggleLightDesc': '点击开关采集器照明',
    'APS_HHBackButton': '返回',
    'APS_HHBackButtonDesc': '返回水培采集器主界面',
    'APS_PowerUsagePerSecondFormat': '每秒耗电：{0}',
    'APS_GenerationTimeFormat': '生成时间：{0}',
    'APS_MatterAnalyzerHasItems': '请先取消扫描再拆解物质分析仪。',
    'APS_PleaseClearReplicatorSlot': '请先清空复制机插槽，再复制其他物品。',
    'APS_PleaseEmptyHarvesterSlot': '采集器插槽非空，请先移除所有物品再清空。',
    'APS_PleaseClearHarvesterSlot': '请先清空采集器插槽，再选择其他物品。',
    'APS_NotBuildOnBase': '未找到基地，请建造在基地上或基地内。',
    'APS_HarvesterSpeedToggle': '速度切换',
    'APS_HarvesterSpeedToggleDesc': '调整样本复制速率。档位：关|最低|低|高|最高',
    'APS_HarvesterAddSample': '样本选择页',
    'APS_HarvesterAddSampleDesc': '打开对话框，为该插槽选择样本',
    'APS_HarvesterDeleteSample': '移除样本',
    'APS_HarvesterDeleteSampleDesc': '清空此插槽。（插槽为空时可直接清空，长按可强制清空）',
    'APS_AutocrafterItemIsBeingCrafted': '无法拆解：自动合成器正在制作物品。',
    'APS_AutocrafterItemsOnBelt': '无法拆解：传送带上还有物品。',
    'APS_CannotSetStandByHasConnections': '无法设为待机：该合成器已连接到其他合成器：{0}',
    'APS_FilterPageInformation': '过滤：{0} | 黑名单：{1} | 已启用过滤器数：{2}',
    'APS_ClearSlotLongPress': '确定要清空此插槽吗？（所有物品将被销毁）',
    'APS_AutocrafterStandbyTxt': '协助模式已启用。\n\n上级合成器：{0}',
    'APS_AutocrafterHoverInformation': '协助模式：{0} | 连续模式：{1} | 限量：{2} | {3}',
    'APS_CraftAmount': '制作数量：{0} | {1}',
    # --- Deep Driller AuxPatcher（key 带 DD_ 前缀） ---
    'DD_AddLubricantButtonToolTip': '为钻机添加润滑剂。',
    'DD_AddPowerButtonToolTip': '为钻机添加电力。',
    'DD_AddProgramButton': '为钻机添加一个升级功能。',
    'DD_AlterraStorageButtonToolTip': '更改阿尔特拉存储连接设置。',
    'DD_AlterraStorageRangeToggleDesc': '切换范围环，显示附近阿尔特拉存储的搜索半径。',
    'DD_AlterraStorageRangeToggleToolTip': '阿尔特拉存储范围查看开关。',
    'DD_AlterraStorageToggleDesc': '切换钻机是否将产物输出到附近的阿尔特拉存储。',
    'DD_AlterraStorageToggleToolTip': '阿尔特拉存储开关。',
    'DD_BaseIDErrorFormat': '基地 {0} 距离过远或 ID 不正确。',
    'DD_BiomeFormat': '当前生物群系：{0}',
    'DD_BlackListDesc': '处于白名单模式时，只有勾选的物品允许进入钻机',
    'DD_BlackListToggleToolTip': '黑名单开关。',
    'DD_DrillBeaconPage': '信标设置页',
    'DD_DrillDeactivated': '钻机已停止',
    'DD_Drilling': '钻探中',
    'DD_ExportToggleButtonToolTip': '切换输出到阿尔特拉存储。',
    'DD_FilterButton': '切换过滤器。',
    'DD_FilterButtonDesc': '启用过滤器后，钻机只会开采勾选的物品',
    'DD_GoToHomeToolTip': '返回主界面。',
    'DD_GoToSettingsToolTip': '前往设置页。',
    'DD_Idle': '待机',
    'DD_IncorrectAmountOfParameterFormat': '参数数量不正确：期望 {0} 个，实际 {1} 个。',
    'DD_IncorrectParameterFormat': '参数类型不正确：期望 {0}，例如 ({1};)。',
    'DD_InvalidClassFormat': '无效的类：{0}。该类不存在，请查阅文档。',
    'DD_InvalidFunctionFormat': '无效的功能：{0}。该功能不存在，请查阅文档。',
    'DD_InventoryStorageFormat': '库存：物品 {0}/{1}',
    'DD_ItemNotAllowed': '无法将此物品放入这里。',
    'DD_ItemsButton': '前往库存页。',
    'DD_LubeRefillButtonDescToolTip': '补充润滑剂储罐，供钻机运行时使用。',
    'DD_LubeRefillButtonToolTip': '补充润滑剂储罐。',
    'DD_NeedsOil': '需要润滑剂',
    'DD_NextPage': '下一页',
    'DD_NoLubricantFound': '背包中没有润滑剂。',
    'DD_NoPower': '无电力',
    'DD_NotOreErrorFormat': '物品 {0} 不是矿石。',
    'DD_OilTankDropContainerTitle': '润滑剂储罐倾倒容器。',
    'DD_OilTankNotEmptyFormat': '暂时无法继续添加润滑剂，请在 {0} 分钟后重试',
    'DD_OnlyPowercellsAllowed': '只允许放入电池。',
    'DD_OresPerDay': '每日矿石量：',
    'DD_PowerConsumption': '电力消耗：',
    'DD_PowercellDrainButtonToolTip': '通过消耗电池补充电力。',
    'DD_PowercellDumpContainerTitle': '电池放电容器。',
    'DD_PrevPage': '上一页',
    'DD_ProgrammingAddBTNDesc': '允许你通过功能为钻机添加更多特性。',
    'DD_ProgrammingButton': '前往编程页。',
    'DD_ProgrammingTemplateBTN': '编程模板。',
    'DD_ProgrammingTemplateBTNDesc': '显示钻机可用的所有功能。',
    'DD_RemoveAllItems': '深钻井内还有物品，请全部取出后再拆解。',
    'DD_SettingsButton': '前往设置页。',
    'DD_Stop': '停止',
    'DD_TakeFormatted': '取出 {0}',
    'DD_ToggleRangeButtonToolTip': '显示/隐藏范围',
    # --- 屏幕上的单词/短语 ---
    'DEEPDRILER': '深钻井',
    'Operation: {0}/{1}': '操作：{0}/{1}',
    'Operation:': '操作：',
    'Operation: 0/0': '操作：0/0',
    'Press: {0} to open interface.': '按 {0} 打开界面。',
    'Yes': '是',
    'No': '否',
    'GrassyPlateaus': '草地高原',
    # 原版 Sand 的 tooltip 在部分语言包里缺失，这里补一条（内容与原版一致）
    'Sand': '沙子',
    # FCS 自定义物品的描述是「字符串本身」作为语言 key（不是 Tooltip_ 前缀）
    'Sand can be used to make glass.': '沙子可以用来制造玻璃。',
    'Tooltip_Sand': '沙子可以用来制造玻璃。',
    'Kelp Forest': '海藻森林',
    'Safe Shallows': '安全浅滩',
    'Mushroom Forest': '蘑菇森林',
    'Grand Reef': '大礁石区',
    'Blood Kelp Zone': '血藻区',
    'Jellyshroom Cave': '水母洞穴',
    'Sparse Reef': '稀疏礁石区',
    'Underwater Islands': '水下群岛',
    'Sea Treader\'s Path': '海行者之路',
    'Dunes': '沙丘',
    'Mountains': '山脉',
    'Bulb Zone': '球根区',
    'Crash Zone': '坠毁区',
    'Crag Field': '峭壁区',
    'Lost River': '失落之河',
    'Inactive Lava Zone': '休眠熔岩区',
    'Active Lava Zone': '活跃熔岩区',
    'Lava Lakes': '熔岩湖',
    'Floating Island': '浮岛',
    'Mountain Island': '山岛',
    '3 chambers for growing DNA Samples scanned by the Matter Analyzer. Suitable for interior and exterior use.':
        '3 个培养舱，用于培育物质分析仪扫描得到的 DNA 样本。室内外均可使用。',
    'Avoid long hours in front of the Fabricator. Program a limited run of items or just keep yourself automatically stocked on an important one.':
        '不必再守在制造机前耗时间。可以设定限量的生产批次，也可以让重要物资自动保持储备。',
    'Builds detailed scans of seeds and non-living material for duplication in the Hydroponic Harvester and Replicator':
        '对种子与非生物材料进行精细扫描，供水培采集器和复制机使用。',
    'Duplicates non-living material scanned by the Matter Analyzer.':
        '复制由物质分析仪扫描过的非生物材料。',
    'Heavy Duty Automated drill platform suitable for all biomes with integrated solar and thermal generators. Requires lubricant.':
        '重型自动钻探平台，内置太阳能与热能发电机，适用于所有生物群系。需要润滑剂。',
    'Light Duty Automated drill platform suitable for all biomes. Requires lubricant and external power.':
        '轻型自动钻探平台，适用于所有生物群系。需要润滑剂与外部供电。',
    'Activate': '激活',
    # PowerStorage hover summary
    'Is Charging: {0}': '充电中：{0}',
    'Storage: {0} / {1} | Percentage: {2}': '储能：{0} / {1} | 百分比：{2}',
}
EXTRA.update(R31_ENERGY_UI)




# Round 30: shop now hands purchases straight to the player.
R30_SHOP = {
    'Your inventory is full - the purchase was cancelled.': '背包已满，购买已取消。',
}
EXTRA.update(R30_SHOP)


# Round 32: the cart totals were built with interpolated English strings.
# Format placeholders are kept so string.Format can fill the number/count.
R32_CART = {
    'Cart Amount: {0:n0}': '购物车金额: {0:n0}',
    'Cart Total: {0}': '购物车数量: {0}',
}
EXTRA.update(R32_CART)


# Round 33: FCS Life Support Solutions.
R33_LIFESUPPORT = {
    # TechType names / descriptions
    'Energy Pill Vending Machine': '能量药丸售货机',
    'Vending Machine for Alterra Energy Pills. Get the performance boost you need when you’re extremely hungry or thirsty.':
        '销售阿尔特拉能量药丸的售货机。在你极度饥饿或口渴时，为你提供所需的性能提升。',
    'Mini Med Bay': '迷你医疗舱',
    'Autonomous Medical Bay for rapid diagnosis and healing. This model contains an integrated 6-slot Medical Kit Fabricator.':
        '可快速诊断与治疗的自动医疗舱。本型号内置 6 格医疗包制造器。',
    'Base Utility Unit': '基地供氧单元',
    'Supplies Oxygen and pressurized Water to your entire base. With pressurized water, the Mini Fountain Filter can operate at any height above the water line.':
        '为整座基地供应氧气与加压水。有了加压水，迷你净水器可在水面上方任意高度工作。',
    'Base Oxygen Tank': '基地氧气罐',
    "Provides pressurized oxygen when connected to it's own Floating Air Pump with Pipe sections. Designed for small habitats; larger habitats may require more units. Move close to see Tank utilization.":
        '通过管道连接专用浮空空气泵后提供加压氧气。为小型基地设计，较大的基地可能需要更多单元。靠近可查看氧气罐使用情况。',
    # Pills
    'Red Adrenaline Pill': '红色肾上腺素药丸',
    'Green Adrenaline Pill': '绿色肾上腺素药丸',
    'Blue Adrenaline Pill': '蓝色肾上腺素药丸',
    'The red adrenaline pill refills your adrenaline bar to give you a 2 minute boost, returning your speed to normal when you are extremely hungry or thirsty.':
        '红色肾上腺素药丸会补满肾上腺素条，提供 2 分钟的加速；在极度饥饿或口渴时让你的速度恢复正常。',
    'The green adrenaline pill refills your adrenaline bar to give you a 1 minute boost, returning your speed to normal when you are extremely hungry or thirsty.':
        '绿色肾上腺素药丸会补满肾上腺素条，提供 1 分钟的加速；在极度饥饿或口渴时让你的速度恢复正常。',
    'The blue adrenaline pill refills your adrenaline bar to give you a 30 second boost, returning your speed to normal when you are extremely hungry or thirsty.':
        '蓝色肾上腺素药丸会补满肾上腺素条，提供 30 秒的加速；在极度饥饿或口渴时让你的速度恢复正常。',
    # AuxPatchers language keys (looked up through Language.main.Get)
    'ALS_Clear': '清空',
    'ALS_Purchase': '购买',
    'ALS_Cost': '费用：{0}',
    'ALS_InvalidItem': '无效的物品编号',
    'ALS_NoDebitCard': '未检测到借记卡',
    'ALS_NotEnoughCredit': '余额不足',
    'ALS_NoMedKitsToTake': '暂无可用的医疗包，请等待其生成。',
    'ALS_HealPlayer': '治疗玩家',
    'ALS_TakeOxygen': '提取氧气',
    'ALS_TakeOxygenDesc': '直接从基地供氧单元获取氧气',
    'ALS_HasPipeAttachment': '氧气罐仍连接着管道，请先断开管道再拆除。',
    # Text baked into the prefabs
    'Take Oxygen': '提取氧气',
    'CLEAR': '清空',
    'PURCHASE': '购买',
    'COST: 0': '费用：0',
    # Runtime hover text
    'Progress: {0}%': '进度：{0}%',
    'Pipe Connected': '管道已连接',
    'Searching for Oxygen Pipe': '正在搜索氧气管道',
    'Pipe Connection Disabled.': '管道连接已禁用。',
    'Active Tanks: {0}, Required Tank Count: {1}': '运行中的氧气罐：{0}，所需数量：{1}',
}
EXTRA.update(R33_LIFESUPPORT)


# Round 34: tooltip captions for every FCS assembly + oxygen tank usage text.
R34_TOOLTIP_AND_TANK = {
    'FCS_HomeSolutions': 'FCS 家居方案',
    'FCS_EnergySolutions': 'FCS 能源方案',
    'FCS_LifeSupportSolutions': 'FCS 生命支持方案',
    "Connects to a Floating Air Pump through the pipe network and provides breathable oxygen for your base while active. Mount it on the outside of a habitat, run a pipe to its inlet and keep the pump running: each connected tank covers part of the base's oxygen demand, so larger bases need more tanks. Move close to see running tanks versus the required count. The Base Utility Unit is an alternative that also supplies pressurized water.":
        '通过管道网络连接到浮空空气泵后，它就能为基地提供可呼吸的氧气。安装在基地外侧，把管道接到进气口，并保持空气泵运行：每个联网的氧气罐可承担基地的一部分氧气需求，基地越大需要的罐越多。靠近可查看运行中的罐数与所需数量。基地供氧单元是另一种选择，并且还能提供加压水。',
}
EXTRA.update(R34_TOOLTIP_AND_TANK)


# Round 35: pills now really boost swim speed; descriptions match behaviour.
R35_PILL_BOOST = {
    'Refills your adrenaline bar for 2 minutes: swim speed +30%, your speed stays normal even when starving or dehydrated, and you take no damage while it lasts.':
        '补满肾上腺素条并持续 2 分钟：游泳速度 +30%，即使极度饥饿或口渴也保持正常速度，持续期间免疫伤害。',
    'Refills your adrenaline bar for 1 minute: swim speed +30%, your speed stays normal even when starving or dehydrated, and you take no damage while it lasts.':
        '补满肾上腺素条并持续 1 分钟：游泳速度 +30%，即使极度饥饿或口渴也保持正常速度，持续期间免疫伤害。',
    'Refills your adrenaline bar for 30 seconds: swim speed +30%, your speed stays normal even when starving or dehydrated, and you take no damage while it lasts.':
        '补满肾上腺素条并持续 30 秒：游泳速度 +30%，即使极度饥饿或口渴也保持正常速度，持续期间免疫伤害。',
}
EXTRA.update(R35_PILL_BOOST)


# Round 36: final pill wording (Seaglide included, all damage blocked).
R36_PILL_FINAL = {
    'Refills your adrenaline bar for 2 minutes: swim and Seaglide speed +70%, your speed stays normal even when starving or dehydrated, and you are immune to all damage while it lasts.':
        '补满肾上腺素条并持续 2 分钟：游泳与推进器速度 +70%，即使极度饥饿或口渴也保持正常速度，持续期间免疫所有伤害。',
    'Refills your adrenaline bar for 1 minute: swim and Seaglide speed +70%, your speed stays normal even when starving or dehydrated, and you are immune to all damage while it lasts.':
        '补满肾上腺素条并持续 1 分钟：游泳与推进器速度 +70%，即使极度饥饿或口渴也保持正常速度，持续期间免疫所有伤害。',
    'Refills your adrenaline bar for 30 seconds: swim and Seaglide speed +70%, your speed stays normal even when starving or dehydrated, and you are immune to all damage while it lasts.':
        '补满肾上腺素条并持续 30 秒：游泳与推进器速度 +70%，即使极度饥饿或口渴也保持正常速度，持续期间免疫所有伤害。',
}
EXTRA.update(R36_PILL_FINAL)


# Round 37: pills also restore oxygen, halve oxygen use and cost food/water.
R37_PILL_OXYGEN = {
    'Refills your adrenaline bar for 2 minutes: instantly restores 80 oxygen, halves oxygen use, boosts swim and Seaglide speed by 70%, keeps your speed normal even when starving or dehydrated, and blocks all damage. Side effect: consumes 10 food and 10 water.':
        '补满肾上腺素条并持续 2 分钟：瞬间补充 80 点氧气、耗氧速度降低 50%，游泳与推进器速度 +70%，虚弱时保持正常速度，期间免疫所有伤害。副作用：消耗 10 点饱食度与 10 点水分。',
    'Refills your adrenaline bar for 1 minute: instantly restores 80 oxygen, halves oxygen use, boosts swim and Seaglide speed by 70%, keeps your speed normal even when starving or dehydrated, and blocks all damage. Side effect: consumes 10 food and 10 water.':
        '补满肾上腺素条并持续 1 分钟：瞬间补充 80 点氧气、耗氧速度降低 50%，游泳与推进器速度 +70%，虚弱时保持正常速度，期间免疫所有伤害。副作用：消耗 10 点饱食度与 10 点水分。',
    'Refills your adrenaline bar for 30 seconds: instantly restores 80 oxygen, halves oxygen use, boosts swim and Seaglide speed by 70%, keeps your speed normal even when starving or dehydrated, and blocks all damage. Side effect: consumes 10 food and 10 water.':
        '补满肾上腺素条并持续 30 秒：瞬间补充 80 点氧气、耗氧速度降低 50%，游泳与推进器速度 +70%，虚弱时保持正常速度，期间免疫所有伤害。副作用：消耗 10 点饱食度与 10 点水分。',
}
EXTRA.update(R37_PILL_OXYGEN)


# Round 38: FCS Storage Solutions.
R38_STORAGE = {
    # Device names
    'Remote Storage Unit': '远程存储单元',
    'Transceiver': '收发器',
    'Item Transfer Unit': '物品传输单元',
    'Server Formatting Station': '服务器格式化台',
    'Terminal S23': '终端 S23',
    'Terminal C48': '终端 C48',
    'Wall Server Rack': '壁挂服务器机架',
    'Floor Server Rack': '落地服务器机架',
    'Antenna': '天线',
    # Device descriptions
    'Freestanding storage unit for 200 items. Suitable for interior and exterior use. Can be used to receive ores directly from an automated drill platform if in range.':
        '可容纳 200 件物品的独立储物单元，室内外均可使用。在范围内时可接收自动钻井平台送来的矿石。',
    'Move items between the Data Storage Network and compatible Units and Devices. Requires Server Rack.':
        '在数据存储网络与兼容的单元/设备之间搬运物品。需要服务器机架。',
    'This station allows to you format your drive to accept or reject certain items or a category of items. Servers DO NOT have to be formatted.':
        '本设备用于格式化驱动器，使其接受或拒绝特定物品或分类。服务器本身无需格式化。',
    'Small, single-item access terminal for the Data Storage Network. Now with multi-item deposit capability.':
        '数据存储网络的小型单物品访问终端，现已支持多物品存入。',
    'Data Storage Control Terminal. Deposit and Withdraw items, automatically unload vehicles, and access the Data Storage Networks at other habitats and cyclops on the Global Network.':
        '数据存储控制终端。可存入/取出物品、自动卸载载具，并通过全球网络访问其它基地与独眼巨人号的数据存储网络。',
    'Holds 6 Data Storage Servers. Requires a wall.': '可放置 6 台数据存储服务器，需要安装在墙面。',
    'Holds 20 Data Storage Disks. Requires a floor.': '可放置 20 块数据存储磁盘，需要安装在地面。',
    'An antenna connects your habitat’s Data Storage System to the Global Data Storage Network of habitats (with antennae) and cyclops (built-in antennae).':
        '天线会把你的基地数据存储系统接入全球数据存储网络，与其它装有天线的基地及独眼巨人号（内置天线）互联。',
    # AuxPatchers keys
    'ASS_OpenAlterraStorage': '打开远程存储',
    'ASS_AlterraStorageDumpContainerTitle': '阿尔特拉存储',
    'ASS_TakeFormat': '取出 {0}',
    'ASS_StorageAmountFormat': '{0}/{1} 件物品',
    'ASS_OpenServerRack': '打开服务器机架',
    'ASS_CloseServerRack': '关闭服务器机架',
    'ASS_AddItemToItemDisplay': '添加物品',
    'ASS_AddItemToItemDisplayDesc': '点击可将物品加入展示台，以显示网络中的数量',
    'ASS_NoItemToTake': '请选择要展示并从网络中取出的物品。',
    'ASS_AddItemToNetwork': '向基地添加物品',
    'ASS_AddItemToNetworkDesc': '允许你向数据存储网络中添加物品。',
    'ASS_Reset': '重置。',
    'ASS_ItemDisplayResetDesc': '重置展示台，以便选择另一件物品进行展示。',
    'ASS_RackCountFormat': '机架：{0}',
    'ASS_ServerCountFormat': '服务器：{0}',
    'ASS_TotalItemFormat': '物品总数：{0}/{1}',
    'ASS_TotalItemFormat2': '物品总数：{0}',
    'ASS_Rename': '重命名',
    'ASS_RenameDesc': '重命名此基地的名称。',
    'ASS_GlobalNetwork': '全球网络',
    'ASS_Multiplier': '倍数',
    'ASS_MultiplierDesc': '允许你一次取出更多物品。',
    'ASS_SearchItem': '搜索物品...',
    'ASS_RackNotEmpty': '无法拆除：机架内仍有物品。',
    'ASS_AddServer': '添加服务器',
    'ASS_AddServerDesc': '将服务器放入格式化台以添加过滤规则。',
    'ASS_FilterItemName': '物品：{0}',
    'ASS_FilterCategoryName': '分类：{0}',
    'ASS_MoonpoolSettings': '月池设置',
    'ASS_AddToBlackList': '将物品加入黑名单',
    'ASS_CraftFormatted': '将 {0} 加入队列',
    'ASS_EnterAmount': '输入数量',
    'ASS_AmountIsZero': '{0} 的数量为 0，请填写具体数量。',
    'ASS_CurrentBase': '[当前基地]',
    'ASS_RemoteBase': '[远程基地]',
    'ASS_IsFormatted': '已格式化：',
    'ASS_Filters': '过滤：',
    'ASS_PowerButton': '电源按钮',
    'ASS_RenameRemoteStorage': '重命名此远程存储',
    'ASS_OpenItemTransferUnit': '点击以增删此基地与设备之间的连接',
    'ASS_PleaseSelectAnItemToCraft': '请点击 (?) 选择要制造的物品。',
    'ASS_MaxTransceiverOperations': '收发器的操作数已达上限，请在基地中再加一个收发器。',
    'ASS_AllItemsNotAvailableToCraft': '材料不足！请查看制造器的「需求未满足」区域。制造器会尝试制造缺少的材料，请经常检查制造器，避免因缺料而卡住。',
    'ASS_DiskEjectButton': '按下弹出按钮以取出磁盘。',
    'ASS_DiskConfigButton': '按下齿轮以添加过滤规则并修改磁盘名称。',
    'ASS_TransceiversCantFilter': '无效操作：收发器无法接受过滤规则。',
    # Prefab labels
    '(Current Base)': '（当前基地）',
    'AVAILABLE BASES': '可用基地',
    'AVAILABLE CRAFTERS IN BASE': '基地内可用制造器',
    'AVAILABLE VEHICLES IN BASES': '基地内可用载具',
    'Add Operation': '添加操作',
    'BLACKLIST': '黑名单',
    'CANCEL': '取消',
    'CONFIRM': '确认',
    'Category': '分类',
    'Category: Name of category': '分类：分类名称',
    'Choose amount to craft.': '选择制造数量。',
    'Choose an item to transfer to this device.': '选择要传输到本设备的物品。',
    'Click the icon below to select an item to craft.': '点击下方图标选择要制造的物品。',
    'Craft': '制造',
    'Crafting': '制造中',
    'Crafting Operations': '制造操作',
    'DEVICES': '设备',
    'DISABLED IN PULL OPERATION MODE': '拉取模式下已禁用',
    'DOCKING SETTINGS': '停靠设置',
    'DONE': '完成',
    'Enter Amount...': '输入数量...',
    'Filter Settings.': '过滤设置。',
    'HARVESTER': '采集器',
    'Is Enabled.': '已启用。',
    'Item': '物品',
    'Item: Name of item': '物品：物品名称',
    'Items/Categories to be allowed': '允许的物品/分类',
    'Keep': '保留',
    'MINERALS': '矿物',
    'Moonpool': '月池',
    'N/A': '不适用',
    'NO': '否',
    'OK': '确定',
    'ORGANICS': '有机物',
    'OTHERS': '其他',
    'PERSONAL': '个人',
    'Perform Pull Operation.': '执行拉取操作。',
    'Press': '按',
    'Pull from vehicles': '从载具拉取',
    'REMOTE STORAGE': '远程存储',
    'REMOTE STORAGE UNIT': '远程存储单元',
    'REPLICATOR': '复制机',
    'Racks:000': '机架：000',
    'Recursive Operation': '递归操作',
    'Requirements:': '需求：',
    'SEABREEZE': '海风',
    'SERVERS': '服务器',
    'SHOW ALL': '显示全部',
    'STORAGE LOCKER': '储物柜',
    'SYNTHETICS': '合成物',
    'Search item...': '搜索物品...',
    'Selected Vehicle Name': '已选载具名称',
    'Servers:000': '服务器：000',
    'This is a test message': '这是一条测试消息',
    'This is a test.': '这是测试。',
    'Total Items:000/000': '物品总数：000/000',
    'Total Operations:000/000': '操作总数：000/000',
    'UNIT ID: 000': '单元编号：000',
    'YES': '是',
    'items in target device unless': '目标设备内的物品，除非',
    'or less of each selected item.': '或更少的每种已选物品。',
    'storage has': '存储中有',
    'to insert item/s': '插入物品',
    'to select a catergory/item to filter this server.': '选择分类/物品来过滤此服务器。',
    'Silver': '银',
    '<color=#00ffffff>[UNITNAME]</color> Item Transceiver Settings': '<color=#00ffffff>[UNITNAME]</color> 物品收发器设置',
}
EXTRA.update(R38_STORAGE)


# Round 39: Storage Solutions leftovers (disk item, runtime labels, Energy platform).
R39_STORAGE_EXTRA = {
    'Data Disk': '数据磁盘',
    'Data Storage for 48 items, formatted to accept all item categories. Place in a Wall Server Rack or Floor Server Rack to connect to Data Storage Network.':
        '可存储 48 件物品的数据存储，已格式化以接受所有物品分类。放入壁挂服务器机架或落地服务器机架即可接入数据存储网络。',
    'Remote Storage': '远程存储',
    'Add server to rack': '将服务器放入机架',
    'Slot {0}': '槽位 {0}',
    'Filters:': '过滤：',
    'No transciever found in base.': '该基地尚未配置收发器操作，请点击齿轮为它添加连接。',
    'Change screen': '切换屏幕',
    'Go Back': '返回',
    'Go to crafting configuration.': '前往制造配置。',
    'Go to moonpool configuration.': '前往月池配置。',
    'ALL': '全部',
    ' Floating platform, built with Operator.': ' 漂浮平台，由操作员建造。',
    'Floating platform, built with Operator.': '漂浮平台，由操作员建造。',
}
EXTRA.update(R39_STORAGE_EXTRA)

EXTRA.update({
    'Extracting items from {0} storage...': '正在从 {0} 的存储中取出物品...',
})

EXTRA.update({
    'Power Usage Per Second: {0}': '每秒耗电：{0}',
    'UNIT ID: {0}': '单元编号：{0}',
    'Item Count: {0}': '物品数量：{0}',
})
