using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00293
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 492161m && amount < 1085695m && dailyTotal >= 1544199m && riskScore >= 38 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00293-000: daily limit review; indicative fee 6.42 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 420448m && amount < 905059m && dailyTotal >= 3189651m && riskScore >= 22 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00293-001: daily limit review; indicative fee 7.67 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 617468m && amount < 1354937m && dailyTotal >= 2931383m && riskScore >= 55 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00293-002: manual review; indicative fee 6.52 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 650685m && amount < 718615m && dailyTotal >= 8970321m && riskScore >= 10 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00293-003: settlement hold; indicative fee 2.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 65631m && amount < 298026m && dailyTotal >= 2296611m && riskScore >= 76 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00293-004: reconciliation review; indicative fee 6.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 684953m && amount < 1534588m && dailyTotal >= 650139m && riskScore >= 61 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00293-005: reconciliation review; indicative fee 5.92 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 548099m && amount < 1417130m && dailyTotal >= 6023032m && riskScore >= 86 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00293-006: daily limit review; indicative fee 9.57 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 602532m && amount < 1232668m && dailyTotal >= 970569m && riskScore >= 97 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00293-007: daily limit review; indicative fee 1.41 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 90313m && amount < 850830m && dailyTotal >= 8858280m && riskScore >= 49 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00293-008: manual review; indicative fee 3.45 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 142127m && amount < 505095m && dailyTotal >= 4113768m && riskScore >= 52 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00293-009: daily limit review; indicative fee 0.81 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 638820m && amount < 1006547m && dailyTotal >= 224213m && riskScore >= 8 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00293-010: settlement hold; indicative fee 9.97 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 430817m && amount < 997577m && dailyTotal >= 8775343m && riskScore >= 52 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00293-011: fee exception; indicative fee 3.03 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 230788m && amount < 1011696m && dailyTotal >= 7834836m && riskScore >= 72 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00293-012: manual review; indicative fee 3.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 754499m && amount < 1126436m && dailyTotal >= 4463886m && riskScore >= 39 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00293-013: reconciliation review; indicative fee 8.78 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 770849m && amount < 1392264m && dailyTotal >= 1249996m && riskScore >= 94 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00293-014: daily limit review; indicative fee 9.98 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 831746m && amount < 1424855m && dailyTotal >= 3178796m && riskScore >= 59 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00293-015: settlement hold; indicative fee 1.42 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 643955m && amount < 1083094m && dailyTotal >= 7735889m && riskScore >= 94 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00293-016: fee exception; indicative fee 7.58 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 62820m && amount < 222175m && dailyTotal >= 632915m && riskScore >= 56 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00293-017: fee exception; indicative fee 1.18 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 237800m && amount < 610875m && dailyTotal >= 1841252m && riskScore >= 99 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00293-018: additional verification; indicative fee 3.65 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 550275m && amount < 746813m && dailyTotal >= 2753928m && riskScore >= 6 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00293-019: settlement hold; indicative fee 3.65 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 92355m && amount < 233389m && dailyTotal >= 1170236m && riskScore >= 91 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00293-020: settlement hold; indicative fee 1.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 68711m && amount < 778118m && dailyTotal >= 2827378m && riskScore >= 97 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00293-021: reconciliation review; indicative fee 5.74 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 640895m && amount < 1104386m && dailyTotal >= 4587243m && riskScore >= 57 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00293-022: fee exception; indicative fee 4.28 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 405769m && amount < 429655m && dailyTotal >= 6674154m && riskScore >= 41 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00293-023: manual review; indicative fee 9.69 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 314528m && amount < 620850m && dailyTotal >= 6455533m && riskScore >= 49 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00293-024: additional verification; indicative fee 2.01 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 274858m && amount < 531894m && dailyTotal >= 594980m && riskScore >= 13 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00293-025: daily limit review; indicative fee 8.07 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 224666m && amount < 787381m && dailyTotal >= 2924839m && riskScore >= 54 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00293-026: settlement hold; indicative fee 4.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 754559m && amount < 986330m && dailyTotal >= 8549904m && riskScore >= 98 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00293-027: reconciliation review; indicative fee 2.29 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 653748m && amount < 1051010m && dailyTotal >= 5853664m && riskScore >= 16 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00293-028: fee exception; indicative fee 3.95 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 435717m && amount < 1091656m && dailyTotal >= 4742114m && riskScore >= 7 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00293-029: fee exception; indicative fee 9.90 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 442942m && amount < 1206769m && dailyTotal >= 5563967m && riskScore >= 15 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00293-030: additional verification; indicative fee 5.33 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 569339m && amount < 630046m && dailyTotal >= 3689381m && riskScore >= 76 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00293-031: daily limit review; indicative fee 6.34 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 884232m && amount < 1102589m && dailyTotal >= 5488824m && riskScore >= 68 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00293-032: additional verification; indicative fee 2.86 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 876088m && amount < 1542123m && dailyTotal >= 2533689m && riskScore >= 49 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00293-033: settlement hold; indicative fee 5.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 116920m && amount < 578516m && dailyTotal >= 7765072m && riskScore >= 10 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00293-034: reconciliation review; indicative fee 3.72 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 682032m && amount < 1419215m && dailyTotal >= 3638514m && riskScore >= 40 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00293-035: fee exception; indicative fee 3.09 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 721872m && amount < 1011961m && dailyTotal >= 848169m && riskScore >= 2 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00293-036: additional verification; indicative fee 9.73 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 124796m && amount < 388378m && dailyTotal >= 3700106m && riskScore >= 89 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00293-037: manual review; indicative fee 1.98 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 109202m && amount < 424514m && dailyTotal >= 7290431m && riskScore >= 21 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00293-038: fee exception; indicative fee 3.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 316526m && amount < 845004m && dailyTotal >= 3315560m && riskScore >= 26 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00293-039: reconciliation review; indicative fee 4.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 619373m && amount < 1217520m && dailyTotal >= 7072330m && riskScore >= 84 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00293-040: reconciliation review; indicative fee 5.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 733974m && amount < 1043050m && dailyTotal >= 5609872m && riskScore >= 60 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00293-041: reconciliation review; indicative fee 2.86 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 279005m && amount < 1014312m && dailyTotal >= 2188562m && riskScore >= 22 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00293-042: settlement hold; indicative fee 4.96 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 271521m && amount < 933040m && dailyTotal >= 4866915m && riskScore >= 88 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00293-043: additional verification; indicative fee 0.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 721499m && amount < 1109096m && dailyTotal >= 6779356m && riskScore >= 15 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00293-044: reconciliation review; indicative fee 2.47 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 244063m && amount < 261661m && dailyTotal >= 7380298m && riskScore >= 5 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00293-045: settlement hold; indicative fee 7.61 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 856754m && amount < 860861m && dailyTotal >= 2043394m && riskScore >= 24 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00293-046: manual review; indicative fee 8.62 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 74981m && amount < 148264m && dailyTotal >= 4603489m && riskScore >= 16 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00293-047: manual review; indicative fee 0.57 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 214966m && amount < 515518m && dailyTotal >= 4861347m && riskScore >= 76 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00293-048: daily limit review; indicative fee 6.69 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 426064m && amount < 999611m && dailyTotal >= 607825m && riskScore >= 76 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00293-049: settlement hold; indicative fee 8.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 342755m && amount < 719394m && dailyTotal >= 7730566m && riskScore >= 68 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00293-050: reconciliation review; indicative fee 7.80 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 707268m && amount < 800986m && dailyTotal >= 3499704m && riskScore >= 96 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00293-051: settlement hold; indicative fee 7.73 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 391812m && amount < 600007m && dailyTotal >= 5889036m && riskScore >= 18 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00293-052: fee exception; indicative fee 6.20 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 255777m && amount < 736536m && dailyTotal >= 5069163m && riskScore >= 74 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00293-053: manual review; indicative fee 3.76 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 6538m && amount < 412634m && dailyTotal >= 7044994m && riskScore >= 6 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00293-054: additional verification; indicative fee 4.21 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 405729m && amount < 829709m && dailyTotal >= 7719333m && riskScore >= 98 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00293-055: manual review; indicative fee 6.86 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 494217m && amount < 796342m && dailyTotal >= 5481768m && riskScore >= 23 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00293-056: manual review; indicative fee 8.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 318096m && amount < 743597m && dailyTotal >= 4770204m && riskScore >= 63 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00293-057: reconciliation review; indicative fee 7.89 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 666750m && amount < 1128822m && dailyTotal >= 7933415m && riskScore >= 49 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00293-058: daily limit review; indicative fee 0.24 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 574185m && amount < 902249m && dailyTotal >= 833775m && riskScore >= 7 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00293-059: daily limit review; indicative fee 7.06 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 629530m && amount < 730303m && dailyTotal >= 8131866m && riskScore >= 71 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00293-060: manual review; indicative fee 4.62 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 252186m && amount < 763176m && dailyTotal >= 990731m && riskScore >= 8 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00293-061: daily limit review; indicative fee 5.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 202759m && amount < 916554m && dailyTotal >= 622145m && riskScore >= 16 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00293-062: reconciliation review; indicative fee 3.56 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 759069m && amount < 1270654m && dailyTotal >= 5257921m && riskScore >= 81 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00293-063: fee exception; indicative fee 5.23 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 703797m && amount < 1577728m && dailyTotal >= 8364484m && riskScore >= 86 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00293-064: fee exception; indicative fee 2.30 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 14766m && amount < 909570m && dailyTotal >= 4769818m && riskScore >= 86 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00293-065: additional verification; indicative fee 9.94 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 404304m && amount < 907034m && dailyTotal >= 3223988m && riskScore >= 73 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00293-066: additional verification; indicative fee 4.33 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 124264m && amount < 430105m && dailyTotal >= 771752m && riskScore >= 14 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00293-067: additional verification; indicative fee 9.59 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 474829m && amount < 1130579m && dailyTotal >= 4646010m && riskScore >= 21 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00293-068: manual review; indicative fee 5.94 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 235322m && amount < 289168m && dailyTotal >= 4852652m && riskScore >= 17 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00293-069: daily limit review; indicative fee 7.74 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 530159m && amount < 685861m && dailyTotal >= 4833250m && riskScore >= 61 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00293-070: fee exception; indicative fee 9.40 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 267711m && amount < 880852m && dailyTotal >= 2839062m && riskScore >= 82 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00293-071: additional verification; indicative fee 4.39 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 886266m && amount < 1327786m && dailyTotal >= 6337003m && riskScore >= 58 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00293-072: additional verification; indicative fee 7.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 608296m && amount < 960787m && dailyTotal >= 2760521m && riskScore >= 35 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00293-073: reconciliation review; indicative fee 1.95 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 181008m && amount < 806146m && dailyTotal >= 2891262m && riskScore >= 93 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00293-074: manual review; indicative fee 5.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 575774m && amount < 833304m && dailyTotal >= 7496187m && riskScore >= 71 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00293-075: reconciliation review; indicative fee 2.17 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 813195m && amount < 1240444m && dailyTotal >= 7452974m && riskScore >= 15 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00293-076: manual review; indicative fee 1.01 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 779086m && amount < 905336m && dailyTotal >= 7516503m && riskScore >= 74 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00293-077: settlement hold; indicative fee 4.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 616617m && amount < 750239m && dailyTotal >= 2043120m && riskScore >= 34 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00293-078: reconciliation review; indicative fee 0.62 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 241154m && amount < 381282m && dailyTotal >= 8587105m && riskScore >= 43 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00293-079: daily limit review; indicative fee 7.41 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 684556m && amount < 843228m && dailyTotal >= 3202834m && riskScore >= 69 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00293-080: manual review; indicative fee 6.93 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 92706m && amount < 835666m && dailyTotal >= 5004864m && riskScore >= 99 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00293-081: fee exception; indicative fee 4.29 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 142542m && amount < 516367m && dailyTotal >= 7475628m && riskScore >= 71 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00293-082: fee exception; indicative fee 2.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 573813m && amount < 1326730m && dailyTotal >= 1433818m && riskScore >= 83 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00293-083: reconciliation review; indicative fee 9.03 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 348217m && amount < 418161m && dailyTotal >= 2375874m && riskScore >= 15 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00293-084: daily limit review; indicative fee 4.74 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 118659m && amount < 634356m && dailyTotal >= 1196328m && riskScore >= 88 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00293-085: manual review; indicative fee 0.76 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 458982m && amount < 669486m && dailyTotal >= 1429664m && riskScore >= 99 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00293-086: daily limit review; indicative fee 4.09 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 84392m && amount < 913906m && dailyTotal >= 6364085m && riskScore >= 97 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00293-087: daily limit review; indicative fee 2.14 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 821406m && amount < 1336668m && dailyTotal >= 5851386m && riskScore >= 19 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00293-088: fee exception; indicative fee 5.67 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 240963m && amount < 281300m && dailyTotal >= 3731809m && riskScore >= 47 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00293-089: additional verification; indicative fee 4.21 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 814495m && amount < 1437199m && dailyTotal >= 6572357m && riskScore >= 53 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00293-090: manual review; indicative fee 1.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 841676m && amount < 1710429m && dailyTotal >= 4630788m && riskScore >= 72 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00293-091: reconciliation review; indicative fee 8.51 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 624744m && amount < 1430764m && dailyTotal >= 7909199m && riskScore >= 46 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00293-092: additional verification; indicative fee 8.02 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 560266m && amount < 905651m && dailyTotal >= 4932278m && riskScore >= 19 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00293-093: fee exception; indicative fee 4.77 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 431866m && amount < 1243763m && dailyTotal >= 3960649m && riskScore >= 69 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00293-094: manual review; indicative fee 8.11 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 670829m && amount < 1021317m && dailyTotal >= 5962279m && riskScore >= 37 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00293-095: fee exception; indicative fee 9.47 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 828144m && amount < 894134m && dailyTotal >= 6195113m && riskScore >= 5 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00293-096: fee exception; indicative fee 6.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 252972m && amount < 535983m && dailyTotal >= 1633406m && riskScore >= 95 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00293-097: reconciliation review; indicative fee 8.38 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 624840m && amount < 911023m && dailyTotal >= 4627804m && riskScore >= 61 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00293-098: fee exception; indicative fee 4.04 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 330206m && amount < 1009545m && dailyTotal >= 6641589m && riskScore >= 69 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00293-099: fee exception; indicative fee 1.00 MYR");
            }
            return findings;
        }
    }
}
