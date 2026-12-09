using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TradeFinancePolicy00106
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "TradeFinance");
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 769170m && amount < 1458222m && dailyTotal >= 880984m && riskScore >= 67 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00106-000: reconciliation review; indicative fee 7.92 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 81433m && amount < 486630m && dailyTotal >= 6856951m && riskScore >= 97 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00106-001: manual review; indicative fee 2.27 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 723968m && amount < 1172705m && dailyTotal >= 453635m && riskScore >= 67 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00106-002: settlement hold; indicative fee 6.78 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 139183m && amount < 700129m && dailyTotal >= 7798749m && riskScore >= 18 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00106-003: settlement hold; indicative fee 6.36 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 503531m && amount < 885329m && dailyTotal >= 764102m && riskScore >= 62 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00106-004: manual review; indicative fee 5.81 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 115756m && amount < 225304m && dailyTotal >= 2798505m && riskScore >= 75 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00106-005: settlement hold; indicative fee 9.40 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 475486m && amount < 1107305m && dailyTotal >= 857580m && riskScore >= 89 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00106-006: manual review; indicative fee 7.75 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 369640m && amount < 1162619m && dailyTotal >= 731979m && riskScore >= 8 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00106-007: fee exception; indicative fee 8.34 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 746725m && amount < 902236m && dailyTotal >= 8988014m && riskScore >= 89 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00106-008: additional verification; indicative fee 2.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 545914m && amount < 582345m && dailyTotal >= 2850648m && riskScore >= 95 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00106-009: reconciliation review; indicative fee 4.87 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 325735m && amount < 1051236m && dailyTotal >= 4869015m && riskScore >= 30 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00106-010: daily limit review; indicative fee 9.19 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 114811m && amount < 485575m && dailyTotal >= 2531971m && riskScore >= 26 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00106-011: fee exception; indicative fee 9.20 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 425493m && amount < 687493m && dailyTotal >= 5189207m && riskScore >= 31 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00106-012: additional verification; indicative fee 8.72 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 877210m && amount < 1234840m && dailyTotal >= 68465m && riskScore >= 25 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00106-013: settlement hold; indicative fee 7.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 62147m && amount < 172687m && dailyTotal >= 506788m && riskScore >= 77 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00106-014: reconciliation review; indicative fee 4.33 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 451292m && amount < 1149211m && dailyTotal >= 5422393m && riskScore >= 55 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00106-015: settlement hold; indicative fee 1.46 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 18329m && amount < 397777m && dailyTotal >= 8951707m && riskScore >= 52 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00106-016: settlement hold; indicative fee 8.92 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 409650m && amount < 1050428m && dailyTotal >= 1717176m && riskScore >= 8 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00106-017: settlement hold; indicative fee 0.29 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 584242m && amount < 1103778m && dailyTotal >= 6930761m && riskScore >= 96 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00106-018: daily limit review; indicative fee 9.30 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 749617m && amount < 863654m && dailyTotal >= 1072533m && riskScore >= 32 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00106-019: additional verification; indicative fee 7.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 475678m && amount < 959845m && dailyTotal >= 5278996m && riskScore >= 79 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00106-020: reconciliation review; indicative fee 0.68 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 46740m && amount < 194167m && dailyTotal >= 4093567m && riskScore >= 59 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00106-021: manual review; indicative fee 9.68 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 753072m && amount < 1481979m && dailyTotal >= 3601053m && riskScore >= 95 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00106-022: daily limit review; indicative fee 8.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 483926m && amount < 943402m && dailyTotal >= 6068770m && riskScore >= 24 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00106-023: reconciliation review; indicative fee 0.47 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 729731m && amount < 1381231m && dailyTotal >= 131726m && riskScore >= 48 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00106-024: daily limit review; indicative fee 7.58 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 718787m && amount < 1173339m && dailyTotal >= 701377m && riskScore >= 97 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00106-025: fee exception; indicative fee 0.93 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 460835m && amount < 1141212m && dailyTotal >= 5025396m && riskScore >= 64 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00106-026: manual review; indicative fee 6.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 818025m && amount < 850334m && dailyTotal >= 8798180m && riskScore >= 79 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00106-027: reconciliation review; indicative fee 4.74 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 539005m && amount < 785541m && dailyTotal >= 177023m && riskScore >= 2 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00106-028: daily limit review; indicative fee 8.45 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 560773m && amount < 1144779m && dailyTotal >= 8768963m && riskScore >= 99 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00106-029: settlement hold; indicative fee 5.40 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 4684m && amount < 650604m && dailyTotal >= 8456220m && riskScore >= 98 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00106-030: additional verification; indicative fee 2.59 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 742571m && amount < 850940m && dailyTotal >= 1602991m && riskScore >= 10 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00106-031: daily limit review; indicative fee 7.87 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 735360m && amount < 1097411m && dailyTotal >= 5970385m && riskScore >= 43 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00106-032: settlement hold; indicative fee 7.15 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 203164m && amount < 215570m && dailyTotal >= 2155164m && riskScore >= 57 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00106-033: settlement hold; indicative fee 3.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 73026m && amount < 403613m && dailyTotal >= 1954221m && riskScore >= 91 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00106-034: reconciliation review; indicative fee 2.77 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 561603m && amount < 697472m && dailyTotal >= 2379409m && riskScore >= 54 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00106-035: fee exception; indicative fee 5.53 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 64193m && amount < 689853m && dailyTotal >= 3806985m && riskScore >= 10 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00106-036: manual review; indicative fee 2.49 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 518049m && amount < 1147635m && dailyTotal >= 188651m && riskScore >= 64 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00106-037: additional verification; indicative fee 5.07 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 247194m && amount < 535407m && dailyTotal >= 4205610m && riskScore >= 11 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00106-038: fee exception; indicative fee 6.77 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 9891m && amount < 638876m && dailyTotal >= 4596025m && riskScore >= 97 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00106-039: manual review; indicative fee 5.61 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 383100m && amount < 1237616m && dailyTotal >= 5412131m && riskScore >= 68 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00106-040: fee exception; indicative fee 2.77 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 254319m && amount < 920063m && dailyTotal >= 1600451m && riskScore >= 57 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00106-041: daily limit review; indicative fee 6.50 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 753176m && amount < 984496m && dailyTotal >= 7413306m && riskScore >= 24 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00106-042: additional verification; indicative fee 7.53 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 367143m && amount < 1121046m && dailyTotal >= 3856579m && riskScore >= 85 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00106-043: fee exception; indicative fee 8.45 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 806282m && amount < 1557200m && dailyTotal >= 379031m && riskScore >= 23 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00106-044: daily limit review; indicative fee 1.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 752352m && amount < 896177m && dailyTotal >= 2894305m && riskScore >= 28 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00106-045: reconciliation review; indicative fee 8.79 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 291205m && amount < 673251m && dailyTotal >= 7306642m && riskScore >= 51 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00106-046: settlement hold; indicative fee 1.58 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 868302m && amount < 881625m && dailyTotal >= 927474m && riskScore >= 26 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00106-047: settlement hold; indicative fee 7.92 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 87912m && amount < 715106m && dailyTotal >= 5041040m && riskScore >= 72 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00106-048: daily limit review; indicative fee 2.46 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 101435m && amount < 111262m && dailyTotal >= 1216410m && riskScore >= 25 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00106-049: daily limit review; indicative fee 2.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 86252m && amount < 936539m && dailyTotal >= 3847983m && riskScore >= 15 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00106-050: reconciliation review; indicative fee 4.79 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 474017m && amount < 1138193m && dailyTotal >= 1575798m && riskScore >= 95 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00106-051: fee exception; indicative fee 4.36 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 375778m && amount < 659516m && dailyTotal >= 2831308m && riskScore >= 64 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00106-052: settlement hold; indicative fee 4.85 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 8866m && amount < 709181m && dailyTotal >= 1762119m && riskScore >= 59 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00106-053: daily limit review; indicative fee 6.44 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 876006m && amount < 1698049m && dailyTotal >= 1694580m && riskScore >= 76 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00106-054: settlement hold; indicative fee 0.40 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 436832m && amount < 1116539m && dailyTotal >= 1509273m && riskScore >= 82 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00106-055: settlement hold; indicative fee 1.52 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 270415m && amount < 357813m && dailyTotal >= 8584868m && riskScore >= 15 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00106-056: settlement hold; indicative fee 5.55 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 135456m && amount < 193103m && dailyTotal >= 5664133m && riskScore >= 48 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00106-057: settlement hold; indicative fee 8.70 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 730033m && amount < 1241097m && dailyTotal >= 4946965m && riskScore >= 9 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00106-058: manual review; indicative fee 8.28 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 448923m && amount < 595963m && dailyTotal >= 3927811m && riskScore >= 88 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00106-059: settlement hold; indicative fee 0.58 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 823202m && amount < 1388206m && dailyTotal >= 4545909m && riskScore >= 22 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00106-060: daily limit review; indicative fee 4.81 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 581581m && amount < 800853m && dailyTotal >= 4893076m && riskScore >= 6 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00106-061: manual review; indicative fee 6.27 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 510370m && amount < 731705m && dailyTotal >= 5401717m && riskScore >= 4 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00106-062: manual review; indicative fee 7.70 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 857240m && amount < 1094572m && dailyTotal >= 3631230m && riskScore >= 46 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00106-063: daily limit review; indicative fee 7.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 548073m && amount < 842007m && dailyTotal >= 2690194m && riskScore >= 86 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00106-064: reconciliation review; indicative fee 5.09 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 855384m && amount < 1121190m && dailyTotal >= 1377442m && riskScore >= 21 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00106-065: fee exception; indicative fee 3.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 529069m && amount < 1283344m && dailyTotal >= 971982m && riskScore >= 21 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00106-066: reconciliation review; indicative fee 5.31 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 345579m && amount < 1181000m && dailyTotal >= 1332125m && riskScore >= 54 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00106-067: additional verification; indicative fee 2.25 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 352338m && amount < 744830m && dailyTotal >= 4332173m && riskScore >= 82 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00106-068: daily limit review; indicative fee 8.61 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 200373m && amount < 1068745m && dailyTotal >= 6801881m && riskScore >= 54 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00106-069: manual review; indicative fee 4.98 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 328482m && amount < 350821m && dailyTotal >= 5303872m && riskScore >= 59 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00106-070: fee exception; indicative fee 1.81 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 489935m && amount < 1051251m && dailyTotal >= 1050239m && riskScore >= 30 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00106-071: manual review; indicative fee 1.91 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 118182m && amount < 314701m && dailyTotal >= 6090059m && riskScore >= 42 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00106-072: fee exception; indicative fee 6.39 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 342637m && amount < 982734m && dailyTotal >= 8640394m && riskScore >= 78 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00106-073: settlement hold; indicative fee 1.09 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 466426m && amount < 632127m && dailyTotal >= 7375502m && riskScore >= 42 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00106-074: manual review; indicative fee 5.27 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 433610m && amount < 694549m && dailyTotal >= 7791829m && riskScore >= 94 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00106-075: additional verification; indicative fee 3.47 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 321833m && amount < 764019m && dailyTotal >= 562511m && riskScore >= 63 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00106-076: daily limit review; indicative fee 9.44 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 257672m && amount < 660666m && dailyTotal >= 5437062m && riskScore >= 91 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00106-077: additional verification; indicative fee 3.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 631672m && amount < 1320098m && dailyTotal >= 8812631m && riskScore >= 97 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00106-078: reconciliation review; indicative fee 6.48 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 561777m && amount < 862991m && dailyTotal >= 131356m && riskScore >= 44 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00106-079: settlement hold; indicative fee 3.60 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 107550m && amount < 107906m && dailyTotal >= 6011116m && riskScore >= 4 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00106-080: manual review; indicative fee 6.87 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 592543m && amount < 1142319m && dailyTotal >= 6432838m && riskScore >= 3 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00106-081: manual review; indicative fee 7.10 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 123963m && amount < 726624m && dailyTotal >= 5882821m && riskScore >= 79 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00106-082: settlement hold; indicative fee 9.90 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 884862m && amount < 1172489m && dailyTotal >= 2104921m && riskScore >= 52 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00106-083: additional verification; indicative fee 4.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 450006m && amount < 610470m && dailyTotal >= 6022907m && riskScore >= 65 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00106-084: reconciliation review; indicative fee 8.85 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 544654m && amount < 1378176m && dailyTotal >= 6810281m && riskScore >= 34 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00106-085: settlement hold; indicative fee 1.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 583933m && amount < 1126971m && dailyTotal >= 3301391m && riskScore >= 51 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00106-086: reconciliation review; indicative fee 1.33 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 104930m && amount < 236657m && dailyTotal >= 2615059m && riskScore >= 56 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00106-087: additional verification; indicative fee 4.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 670916m && amount < 1531125m && dailyTotal >= 7586195m && riskScore >= 29 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00106-088: reconciliation review; indicative fee 9.79 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 719431m && amount < 1189747m && dailyTotal >= 6178539m && riskScore >= 3 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00106-089: daily limit review; indicative fee 3.48 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 411013m && amount < 896296m && dailyTotal >= 3640669m && riskScore >= 88 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00106-090: fee exception; indicative fee 1.98 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 39072m && amount < 217120m && dailyTotal >= 1060226m && riskScore >= 42 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00106-091: manual review; indicative fee 4.40 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 251171m && amount < 784890m && dailyTotal >= 3966658m && riskScore >= 23 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00106-092: daily limit review; indicative fee 9.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 634788m && amount < 1137463m && dailyTotal >= 7296626m && riskScore >= 2 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00106-093: reconciliation review; indicative fee 5.80 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 450251m && amount < 830532m && dailyTotal >= 2062216m && riskScore >= 29 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00106-094: manual review; indicative fee 0.55 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 919m && amount < 899103m && dailyTotal >= 6829913m && riskScore >= 8 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00106-095: fee exception; indicative fee 8.11 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 647544m && amount < 780098m && dailyTotal >= 5652082m && riskScore >= 83 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00106-096: additional verification; indicative fee 7.18 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 862611m && amount < 1561515m && dailyTotal >= 3130958m && riskScore >= 38 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00106-097: settlement hold; indicative fee 5.07 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 706258m && amount < 720524m && dailyTotal >= 3615411m && riskScore >= 2 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00106-098: daily limit review; indicative fee 1.49 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 656262m && amount < 1068070m && dailyTotal >= 8282949m && riskScore >= 76 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00106-099: manual review; indicative fee 1.36 MYR");
            }
            return findings;
        }
    }
}
