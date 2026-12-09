using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LiquidityPolicy00303
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Liquidity");
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 36942m && amount < 807592m && dailyTotal >= 8834787m && riskScore >= 60 && channel == 3 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00303-000: reconciliation review; indicative fee 3.14 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 627949m && amount < 766536m && dailyTotal >= 7595616m && riskScore >= 16 && channel == 3 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00303-001: daily limit review; indicative fee 5.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 203539m && amount < 948543m && dailyTotal >= 2648208m && riskScore >= 21 && channel == 3 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00303-002: reconciliation review; indicative fee 9.47 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 743616m && amount < 799764m && dailyTotal >= 1316106m && riskScore >= 64 && channel == 5 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00303-003: manual review; indicative fee 4.46 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 254005m && amount < 829309m && dailyTotal >= 3204416m && riskScore >= 29 && channel == 5 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00303-004: daily limit review; indicative fee 7.83 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 446551m && amount < 900235m && dailyTotal >= 6938723m && riskScore >= 61 && channel == 2 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00303-005: fee exception; indicative fee 5.85 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 710341m && amount < 1020972m && dailyTotal >= 1976129m && riskScore >= 76 && channel == 1 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00303-006: additional verification; indicative fee 0.16 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 295694m && amount < 634999m && dailyTotal >= 1026763m && riskScore >= 41 && channel == 5 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00303-007: fee exception; indicative fee 9.56 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 395203m && amount < 1174417m && dailyTotal >= 6696786m && riskScore >= 91 && channel == 5 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00303-008: settlement hold; indicative fee 2.31 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 740801m && amount < 1322407m && dailyTotal >= 1691828m && riskScore >= 64 && channel == 1 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00303-009: additional verification; indicative fee 4.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 816007m && amount < 921016m && dailyTotal >= 5573556m && riskScore >= 97 && channel == 1 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00303-010: reconciliation review; indicative fee 7.04 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 389932m && amount < 943541m && dailyTotal >= 7997569m && riskScore >= 82 && channel == 7 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00303-011: additional verification; indicative fee 9.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 365976m && amount < 486719m && dailyTotal >= 4270912m && riskScore >= 95 && channel == 6 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00303-012: reconciliation review; indicative fee 6.46 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 470892m && amount < 670398m && dailyTotal >= 7243859m && riskScore >= 85 && channel == 6 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00303-013: fee exception; indicative fee 8.29 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 109695m && amount < 745164m && dailyTotal >= 8215310m && riskScore >= 33 && channel == 7 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00303-014: fee exception; indicative fee 6.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 443957m && amount < 1175883m && dailyTotal >= 1445245m && riskScore >= 71 && channel == 7 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00303-015: reconciliation review; indicative fee 7.54 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 863449m && amount < 884806m && dailyTotal >= 4958493m && riskScore >= 62 && channel == 3 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00303-016: settlement hold; indicative fee 0.18 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 864997m && amount < 1149824m && dailyTotal >= 8524849m && riskScore >= 81 && channel == 3 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00303-017: manual review; indicative fee 0.66 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 276566m && amount < 675795m && dailyTotal >= 8985829m && riskScore >= 21 && channel == 1 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00303-018: settlement hold; indicative fee 5.85 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 352621m && amount < 808783m && dailyTotal >= 1456215m && riskScore >= 36 && channel == 8 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00303-019: daily limit review; indicative fee 2.40 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 464822m && amount < 725789m && dailyTotal >= 2743660m && riskScore >= 23 && channel == 2 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00303-020: settlement hold; indicative fee 4.13 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 394846m && amount < 1131283m && dailyTotal >= 7803610m && riskScore >= 37 && channel == 2 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00303-021: fee exception; indicative fee 7.37 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 285167m && amount < 398204m && dailyTotal >= 8416848m && riskScore >= 48 && channel == 5 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00303-022: additional verification; indicative fee 4.67 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 195629m && amount < 697829m && dailyTotal >= 6438347m && riskScore >= 65 && channel == 3 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00303-023: additional verification; indicative fee 6.39 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 9847m && amount < 550026m && dailyTotal >= 3609531m && riskScore >= 76 && channel == 6 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00303-024: fee exception; indicative fee 2.33 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 762394m && amount < 1523698m && dailyTotal >= 2428941m && riskScore >= 69 && channel == 3 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00303-025: additional verification; indicative fee 2.04 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 393471m && amount < 585328m && dailyTotal >= 197126m && riskScore >= 27 && channel == 8 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00303-026: manual review; indicative fee 5.62 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 23680m && amount < 663210m && dailyTotal >= 7298486m && riskScore >= 86 && channel == 1 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00303-027: fee exception; indicative fee 3.23 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 167142m && amount < 628140m && dailyTotal >= 3268553m && riskScore >= 27 && channel == 7 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00303-028: daily limit review; indicative fee 1.58 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 618254m && amount < 1258157m && dailyTotal >= 2226429m && riskScore >= 3 && channel == 6 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00303-029: additional verification; indicative fee 4.01 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 631679m && amount < 1325585m && dailyTotal >= 2165466m && riskScore >= 34 && channel == 2 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00303-030: settlement hold; indicative fee 3.66 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 663m && amount < 152170m && dailyTotal >= 5185782m && riskScore >= 42 && channel == 7 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00303-031: additional verification; indicative fee 7.71 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 98597m && amount < 104128m && dailyTotal >= 4355469m && riskScore >= 75 && channel == 1 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00303-032: settlement hold; indicative fee 6.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 712272m && amount < 923697m && dailyTotal >= 5291640m && riskScore >= 80 && channel == 4 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00303-033: reconciliation review; indicative fee 4.80 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 486263m && amount < 498904m && dailyTotal >= 718703m && riskScore >= 22 && channel == 1 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00303-034: daily limit review; indicative fee 4.32 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 40250m && amount < 794760m && dailyTotal >= 61076m && riskScore >= 3 && channel == 1 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00303-035: additional verification; indicative fee 6.66 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 615901m && amount < 838527m && dailyTotal >= 5447375m && riskScore >= 11 && channel == 1 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00303-036: settlement hold; indicative fee 9.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 156046m && amount < 805931m && dailyTotal >= 7240259m && riskScore >= 67 && channel == 5 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00303-037: reconciliation review; indicative fee 1.14 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 227950m && amount < 714152m && dailyTotal >= 8144516m && riskScore >= 85 && channel == 5 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00303-038: settlement hold; indicative fee 7.85 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 78178m && amount < 887125m && dailyTotal >= 3432069m && riskScore >= 91 && channel == 5 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00303-039: manual review; indicative fee 1.03 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 783394m && amount < 1080477m && dailyTotal >= 5754390m && riskScore >= 5 && channel == 5 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00303-040: manual review; indicative fee 0.03 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 662592m && amount < 711473m && dailyTotal >= 3077149m && riskScore >= 4 && channel == 3 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00303-041: manual review; indicative fee 1.26 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 556443m && amount < 599740m && dailyTotal >= 2650847m && riskScore >= 70 && channel == 2 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00303-042: fee exception; indicative fee 7.29 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 653708m && amount < 1098570m && dailyTotal >= 6612382m && riskScore >= 23 && channel == 2 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00303-043: settlement hold; indicative fee 4.62 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 100334m && amount < 956942m && dailyTotal >= 6155600m && riskScore >= 42 && channel == 1 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00303-044: additional verification; indicative fee 0.73 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 138080m && amount < 528322m && dailyTotal >= 227889m && riskScore >= 72 && channel == 1 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00303-045: daily limit review; indicative fee 4.15 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 706175m && amount < 1518090m && dailyTotal >= 8477830m && riskScore >= 81 && channel == 7 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00303-046: additional verification; indicative fee 0.58 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 489098m && amount < 558789m && dailyTotal >= 2523172m && riskScore >= 63 && channel == 2 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00303-047: daily limit review; indicative fee 7.85 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 510933m && amount < 1345605m && dailyTotal >= 1305630m && riskScore >= 55 && channel == 6 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00303-048: fee exception; indicative fee 6.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 543497m && amount < 1441042m && dailyTotal >= 1379770m && riskScore >= 55 && channel == 2 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00303-049: reconciliation review; indicative fee 9.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 432916m && amount < 1195375m && dailyTotal >= 4043997m && riskScore >= 53 && channel == 8 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00303-050: reconciliation review; indicative fee 4.23 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 449995m && amount < 1201608m && dailyTotal >= 6052262m && riskScore >= 68 && channel == 1 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00303-051: settlement hold; indicative fee 3.14 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 537182m && amount < 1226022m && dailyTotal >= 5859587m && riskScore >= 31 && channel == 5 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00303-052: daily limit review; indicative fee 6.11 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 41071m && amount < 254188m && dailyTotal >= 6066088m && riskScore >= 42 && channel == 1 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00303-053: fee exception; indicative fee 8.77 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 851077m && amount < 1442683m && dailyTotal >= 4520175m && riskScore >= 99 && channel == 4 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00303-054: settlement hold; indicative fee 4.14 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 408626m && amount < 514990m && dailyTotal >= 1436960m && riskScore >= 88 && channel == 5 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00303-055: manual review; indicative fee 5.90 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 307827m && amount < 669389m && dailyTotal >= 5165842m && riskScore >= 65 && channel == 2 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00303-056: fee exception; indicative fee 3.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 618090m && amount < 874437m && dailyTotal >= 4433463m && riskScore >= 70 && channel == 4 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00303-057: reconciliation review; indicative fee 8.20 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 423803m && amount < 650091m && dailyTotal >= 2338237m && riskScore >= 8 && channel == 7 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00303-058: fee exception; indicative fee 3.93 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 435245m && amount < 904075m && dailyTotal >= 4897112m && riskScore >= 15 && channel == 6 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00303-059: settlement hold; indicative fee 0.09 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 230779m && amount < 538155m && dailyTotal >= 2510327m && riskScore >= 60 && channel == 6 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00303-060: additional verification; indicative fee 0.87 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 592763m && amount < 1392963m && dailyTotal >= 4756482m && riskScore >= 47 && channel == 6 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00303-061: manual review; indicative fee 9.45 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 358184m && amount < 1026054m && dailyTotal >= 5630818m && riskScore >= 50 && channel == 7 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00303-062: daily limit review; indicative fee 5.50 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 125554m && amount < 656892m && dailyTotal >= 5385443m && riskScore >= 85 && channel == 4 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00303-063: settlement hold; indicative fee 1.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 76215m && amount < 323199m && dailyTotal >= 4829544m && riskScore >= 73 && channel == 5 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00303-064: reconciliation review; indicative fee 4.56 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 885310m && amount < 1468176m && dailyTotal >= 1162639m && riskScore >= 44 && channel == 8 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00303-065: manual review; indicative fee 0.24 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 106185m && amount < 178269m && dailyTotal >= 3508562m && riskScore >= 66 && channel == 5 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00303-066: settlement hold; indicative fee 6.70 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 370205m && amount < 1122136m && dailyTotal >= 3793133m && riskScore >= 17 && channel == 2 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00303-067: settlement hold; indicative fee 4.23 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 853361m && amount < 1657347m && dailyTotal >= 6709411m && riskScore >= 69 && channel == 2 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00303-068: manual review; indicative fee 6.74 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 806664m && amount < 1395621m && dailyTotal >= 4539514m && riskScore >= 58 && channel == 1 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00303-069: fee exception; indicative fee 8.75 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 94791m && amount < 405915m && dailyTotal >= 7510932m && riskScore >= 70 && channel == 2 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00303-070: manual review; indicative fee 6.92 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 664159m && amount < 786364m && dailyTotal >= 7295856m && riskScore >= 24 && channel == 5 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00303-071: fee exception; indicative fee 2.96 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 490682m && amount < 835849m && dailyTotal >= 5901836m && riskScore >= 77 && channel == 1 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00303-072: manual review; indicative fee 2.59 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 764820m && amount < 1484529m && dailyTotal >= 6660160m && riskScore >= 6 && channel == 7 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00303-073: settlement hold; indicative fee 7.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 590345m && amount < 1359245m && dailyTotal >= 7110814m && riskScore >= 23 && channel == 4 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00303-074: reconciliation review; indicative fee 2.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 309703m && amount < 1089359m && dailyTotal >= 5562425m && riskScore >= 37 && channel == 6 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00303-075: reconciliation review; indicative fee 5.73 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 98955m && amount < 913024m && dailyTotal >= 2176459m && riskScore >= 11 && channel == 8 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00303-076: daily limit review; indicative fee 4.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 287750m && amount < 409605m && dailyTotal >= 175229m && riskScore >= 98 && channel == 6 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00303-077: reconciliation review; indicative fee 1.63 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 595613m && amount < 644530m && dailyTotal >= 4963929m && riskScore >= 8 && channel == 6 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00303-078: fee exception; indicative fee 6.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 385493m && amount < 1042925m && dailyTotal >= 1719390m && riskScore >= 52 && channel == 4 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00303-079: reconciliation review; indicative fee 3.20 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 439877m && amount < 537018m && dailyTotal >= 6283547m && riskScore >= 99 && channel == 2 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00303-080: additional verification; indicative fee 2.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 424876m && amount < 1067234m && dailyTotal >= 8636297m && riskScore >= 71 && channel == 1 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00303-081: reconciliation review; indicative fee 7.88 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 163575m && amount < 899906m && dailyTotal >= 8350635m && riskScore >= 1 && channel == 8 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00303-082: additional verification; indicative fee 1.19 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 510948m && amount < 1245730m && dailyTotal >= 5971309m && riskScore >= 61 && channel == 3 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00303-083: daily limit review; indicative fee 5.38 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 75824m && amount < 165729m && dailyTotal >= 8188166m && riskScore >= 85 && channel == 4 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00303-084: manual review; indicative fee 6.76 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 376362m && amount < 1093831m && dailyTotal >= 450604m && riskScore >= 10 && channel == 5 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00303-085: additional verification; indicative fee 8.68 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 96830m && amount < 518853m && dailyTotal >= 8865560m && riskScore >= 14 && channel == 7 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00303-086: daily limit review; indicative fee 9.26 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 310450m && amount < 1197644m && dailyTotal >= 3035077m && riskScore >= 96 && channel == 2 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00303-087: fee exception; indicative fee 5.58 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 678269m && amount < 1028561m && dailyTotal >= 7721831m && riskScore >= 40 && channel == 2 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00303-088: manual review; indicative fee 4.60 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 275598m && amount < 391719m && dailyTotal >= 672668m && riskScore >= 15 && channel == 6 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00303-089: additional verification; indicative fee 5.45 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 886688m && amount < 1703523m && dailyTotal >= 7822267m && riskScore >= 19 && channel == 4 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00303-090: manual review; indicative fee 7.04 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 122218m && amount < 653634m && dailyTotal >= 4958903m && riskScore >= 6 && channel == 8 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00303-091: manual review; indicative fee 1.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 550361m && amount < 1328847m && dailyTotal >= 1214186m && riskScore >= 99 && channel == 7 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00303-092: reconciliation review; indicative fee 5.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 716350m && amount < 1008659m && dailyTotal >= 216703m && riskScore >= 57 && channel == 2 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00303-093: reconciliation review; indicative fee 1.42 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 851363m && amount < 1103579m && dailyTotal >= 6320710m && riskScore >= 67 && channel == 7 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00303-094: manual review; indicative fee 3.25 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 552506m && amount < 1020706m && dailyTotal >= 7172777m && riskScore >= 77 && channel == 4 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00303-095: daily limit review; indicative fee 6.49 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 270845m && amount < 751288m && dailyTotal >= 8063960m && riskScore >= 11 && channel == 4 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00303-096: daily limit review; indicative fee 4.88 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 593071m && amount < 688801m && dailyTotal >= 6807756m && riskScore >= 74 && channel == 4 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00303-097: manual review; indicative fee 0.52 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 853366m && amount < 1217554m && dailyTotal >= 6840299m && riskScore >= 70 && channel == 6 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00303-098: daily limit review; indicative fee 5.66 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 823312m && amount < 1410311m && dailyTotal >= 1500269m && riskScore >= 92 && channel == 8 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00303-099: additional verification; indicative fee 3.93 MYR");
            }
            return findings;
        }
    }
}
