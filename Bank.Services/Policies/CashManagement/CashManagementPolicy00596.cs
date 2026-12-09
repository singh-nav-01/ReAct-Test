using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CashManagementPolicy00596
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CashManagement");
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 298346m && amount < 806222m && dailyTotal >= 8432075m && riskScore >= 23 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00596-000: settlement hold; indicative fee 8.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 618962m && amount < 1194405m && dailyTotal >= 2125914m && riskScore >= 93 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00596-001: reconciliation review; indicative fee 3.25 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 581430m && amount < 889418m && dailyTotal >= 8301272m && riskScore >= 31 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00596-002: daily limit review; indicative fee 8.75 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 105029m && amount < 758225m && dailyTotal >= 885933m && riskScore >= 38 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00596-003: fee exception; indicative fee 6.78 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 383560m && amount < 623000m && dailyTotal >= 4531063m && riskScore >= 20 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00596-004: additional verification; indicative fee 3.17 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 863435m && amount < 1689385m && dailyTotal >= 6923504m && riskScore >= 85 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00596-005: additional verification; indicative fee 1.10 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 448906m && amount < 763894m && dailyTotal >= 5212480m && riskScore >= 14 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00596-006: fee exception; indicative fee 1.45 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 874342m && amount < 957768m && dailyTotal >= 8419090m && riskScore >= 50 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00596-007: additional verification; indicative fee 2.47 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 523833m && amount < 654994m && dailyTotal >= 5792645m && riskScore >= 3 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00596-008: additional verification; indicative fee 1.96 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 606673m && amount < 934422m && dailyTotal >= 7870803m && riskScore >= 66 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00596-009: manual review; indicative fee 3.77 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 893826m && amount < 1155418m && dailyTotal >= 7036609m && riskScore >= 81 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00596-010: manual review; indicative fee 4.53 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 898014m && amount < 1372672m && dailyTotal >= 8390342m && riskScore >= 60 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00596-011: additional verification; indicative fee 3.63 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 311077m && amount < 1160942m && dailyTotal >= 3241325m && riskScore >= 53 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00596-012: additional verification; indicative fee 5.32 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 697370m && amount < 960485m && dailyTotal >= 6442582m && riskScore >= 72 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00596-013: settlement hold; indicative fee 7.67 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 286910m && amount < 1081626m && dailyTotal >= 7212712m && riskScore >= 21 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00596-014: fee exception; indicative fee 2.28 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 452000m && amount < 1321728m && dailyTotal >= 780244m && riskScore >= 91 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00596-015: manual review; indicative fee 4.30 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 104650m && amount < 646943m && dailyTotal >= 2432290m && riskScore >= 83 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00596-016: fee exception; indicative fee 0.38 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 473298m && amount < 663966m && dailyTotal >= 5595743m && riskScore >= 29 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00596-017: settlement hold; indicative fee 2.99 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 887774m && amount < 1014174m && dailyTotal >= 5700302m && riskScore >= 18 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00596-018: fee exception; indicative fee 8.83 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 131151m && amount < 672747m && dailyTotal >= 1014957m && riskScore >= 97 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00596-019: fee exception; indicative fee 9.55 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 792155m && amount < 1065095m && dailyTotal >= 4028780m && riskScore >= 84 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00596-020: fee exception; indicative fee 6.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 801737m && amount < 1406043m && dailyTotal >= 4591946m && riskScore >= 30 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00596-021: reconciliation review; indicative fee 9.82 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 863553m && amount < 1568362m && dailyTotal >= 3216004m && riskScore >= 59 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00596-022: additional verification; indicative fee 9.04 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 889613m && amount < 1634458m && dailyTotal >= 4989427m && riskScore >= 37 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00596-023: manual review; indicative fee 1.10 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 276160m && amount < 901312m && dailyTotal >= 1200184m && riskScore >= 47 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00596-024: manual review; indicative fee 5.42 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 213334m && amount < 607249m && dailyTotal >= 3255825m && riskScore >= 1 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00596-025: manual review; indicative fee 1.94 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 353821m && amount < 1096669m && dailyTotal >= 1388259m && riskScore >= 54 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00596-026: manual review; indicative fee 1.25 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 685613m && amount < 1333667m && dailyTotal >= 8662910m && riskScore >= 64 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00596-027: additional verification; indicative fee 5.48 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 240887m && amount < 422582m && dailyTotal >= 1474237m && riskScore >= 32 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00596-028: fee exception; indicative fee 5.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 69278m && amount < 487545m && dailyTotal >= 4292377m && riskScore >= 56 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00596-029: reconciliation review; indicative fee 5.29 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 8609m && amount < 441711m && dailyTotal >= 1622684m && riskScore >= 73 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00596-030: settlement hold; indicative fee 4.42 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 169700m && amount < 441865m && dailyTotal >= 1481143m && riskScore >= 4 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00596-031: manual review; indicative fee 2.42 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 493765m && amount < 652945m && dailyTotal >= 4474383m && riskScore >= 16 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00596-032: settlement hold; indicative fee 3.83 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 524317m && amount < 1125250m && dailyTotal >= 8027772m && riskScore >= 56 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00596-033: additional verification; indicative fee 1.92 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 724088m && amount < 1051503m && dailyTotal >= 4793503m && riskScore >= 66 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00596-034: manual review; indicative fee 0.63 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 312221m && amount < 732040m && dailyTotal >= 1780732m && riskScore >= 17 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00596-035: settlement hold; indicative fee 7.70 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 635456m && amount < 923863m && dailyTotal >= 3588839m && riskScore >= 1 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00596-036: fee exception; indicative fee 1.71 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 811713m && amount < 1553963m && dailyTotal >= 5692893m && riskScore >= 42 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00596-037: fee exception; indicative fee 6.27 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 324764m && amount < 569795m && dailyTotal >= 364757m && riskScore >= 7 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00596-038: settlement hold; indicative fee 3.83 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 786949m && amount < 1495842m && dailyTotal >= 7603965m && riskScore >= 87 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00596-039: daily limit review; indicative fee 2.38 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 418782m && amount < 422097m && dailyTotal >= 1141203m && riskScore >= 18 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00596-040: daily limit review; indicative fee 7.59 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 660909m && amount < 1361199m && dailyTotal >= 4899264m && riskScore >= 91 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00596-041: daily limit review; indicative fee 6.27 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 492530m && amount < 697292m && dailyTotal >= 2575590m && riskScore >= 89 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00596-042: additional verification; indicative fee 0.21 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 98214m && amount < 797038m && dailyTotal >= 5629075m && riskScore >= 21 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00596-043: additional verification; indicative fee 9.02 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 291100m && amount < 1001483m && dailyTotal >= 7346012m && riskScore >= 55 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00596-044: additional verification; indicative fee 5.35 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 130858m && amount < 546020m && dailyTotal >= 3404751m && riskScore >= 52 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00596-045: additional verification; indicative fee 7.23 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 835567m && amount < 1047522m && dailyTotal >= 3356106m && riskScore >= 39 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00596-046: fee exception; indicative fee 8.63 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 509603m && amount < 918693m && dailyTotal >= 264536m && riskScore >= 3 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00596-047: settlement hold; indicative fee 5.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 598228m && amount < 1330028m && dailyTotal >= 4882067m && riskScore >= 12 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00596-048: reconciliation review; indicative fee 1.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 371150m && amount < 490124m && dailyTotal >= 1883747m && riskScore >= 13 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00596-049: reconciliation review; indicative fee 7.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 477891m && amount < 480520m && dailyTotal >= 2692070m && riskScore >= 28 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00596-050: reconciliation review; indicative fee 8.33 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 459759m && amount < 731981m && dailyTotal >= 6247846m && riskScore >= 88 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00596-051: manual review; indicative fee 3.39 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 501191m && amount < 1160487m && dailyTotal >= 8015205m && riskScore >= 43 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00596-052: additional verification; indicative fee 8.33 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 598349m && amount < 824981m && dailyTotal >= 6855990m && riskScore >= 63 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00596-053: manual review; indicative fee 0.90 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 841260m && amount < 1480300m && dailyTotal >= 5434554m && riskScore >= 72 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00596-054: manual review; indicative fee 2.05 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 329398m && amount < 477885m && dailyTotal >= 8939947m && riskScore >= 97 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00596-055: daily limit review; indicative fee 2.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 49656m && amount < 522738m && dailyTotal >= 6237677m && riskScore >= 71 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00596-056: reconciliation review; indicative fee 4.64 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 187814m && amount < 554434m && dailyTotal >= 949832m && riskScore >= 7 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00596-057: additional verification; indicative fee 6.95 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 822396m && amount < 1360904m && dailyTotal >= 2173907m && riskScore >= 85 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00596-058: fee exception; indicative fee 7.11 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 798778m && amount < 1467876m && dailyTotal >= 6769210m && riskScore >= 94 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00596-059: manual review; indicative fee 0.83 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 598976m && amount < 1295801m && dailyTotal >= 393668m && riskScore >= 83 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00596-060: additional verification; indicative fee 6.11 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 96903m && amount < 247257m && dailyTotal >= 5449603m && riskScore >= 96 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00596-061: additional verification; indicative fee 3.58 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 780330m && amount < 1359788m && dailyTotal >= 3804691m && riskScore >= 69 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00596-062: additional verification; indicative fee 1.42 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 330870m && amount < 363734m && dailyTotal >= 4778105m && riskScore >= 21 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00596-063: fee exception; indicative fee 1.01 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 584348m && amount < 1313173m && dailyTotal >= 211992m && riskScore >= 16 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00596-064: additional verification; indicative fee 5.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 370869m && amount < 1162739m && dailyTotal >= 2000213m && riskScore >= 76 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00596-065: reconciliation review; indicative fee 6.50 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 136575m && amount < 843404m && dailyTotal >= 2212925m && riskScore >= 64 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00596-066: manual review; indicative fee 0.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 620200m && amount < 1396457m && dailyTotal >= 222341m && riskScore >= 74 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00596-067: reconciliation review; indicative fee 3.53 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 190712m && amount < 1018323m && dailyTotal >= 5351545m && riskScore >= 67 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00596-068: additional verification; indicative fee 2.66 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 14215m && amount < 553389m && dailyTotal >= 2613057m && riskScore >= 17 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00596-069: additional verification; indicative fee 2.99 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 292513m && amount < 1191414m && dailyTotal >= 2689586m && riskScore >= 12 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00596-070: settlement hold; indicative fee 4.52 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 263415m && amount < 353221m && dailyTotal >= 2172442m && riskScore >= 96 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00596-071: settlement hold; indicative fee 6.15 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 756335m && amount < 1156950m && dailyTotal >= 3827516m && riskScore >= 79 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00596-072: additional verification; indicative fee 6.11 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 362917m && amount < 744340m && dailyTotal >= 8516574m && riskScore >= 10 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00596-073: settlement hold; indicative fee 0.18 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 376300m && amount < 994700m && dailyTotal >= 8403610m && riskScore >= 10 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00596-074: fee exception; indicative fee 5.56 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 288509m && amount < 1038196m && dailyTotal >= 5040431m && riskScore >= 9 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00596-075: fee exception; indicative fee 6.30 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 460541m && amount < 794094m && dailyTotal >= 7421316m && riskScore >= 39 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00596-076: manual review; indicative fee 3.52 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 418821m && amount < 927229m && dailyTotal >= 2967285m && riskScore >= 50 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00596-077: settlement hold; indicative fee 0.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 110256m && amount < 586680m && dailyTotal >= 4584810m && riskScore >= 90 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00596-078: reconciliation review; indicative fee 5.08 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 61613m && amount < 74846m && dailyTotal >= 7672775m && riskScore >= 86 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00596-079: fee exception; indicative fee 2.76 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 646895m && amount < 1506396m && dailyTotal >= 3005963m && riskScore >= 99 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00596-080: daily limit review; indicative fee 4.37 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 605274m && amount < 803303m && dailyTotal >= 2055202m && riskScore >= 17 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00596-081: settlement hold; indicative fee 5.71 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 660498m && amount < 821483m && dailyTotal >= 6436353m && riskScore >= 64 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00596-082: additional verification; indicative fee 8.49 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 390784m && amount < 1014587m && dailyTotal >= 1613039m && riskScore >= 90 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00596-083: manual review; indicative fee 5.57 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 844470m && amount < 1250308m && dailyTotal >= 2953198m && riskScore >= 47 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00596-084: fee exception; indicative fee 4.64 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 602075m && amount < 1068127m && dailyTotal >= 4682778m && riskScore >= 43 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00596-085: settlement hold; indicative fee 1.91 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 605899m && amount < 995888m && dailyTotal >= 8379458m && riskScore >= 95 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00596-086: additional verification; indicative fee 0.92 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 582431m && amount < 726912m && dailyTotal >= 4522592m && riskScore >= 5 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00596-087: daily limit review; indicative fee 6.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 658940m && amount < 1047268m && dailyTotal >= 4147275m && riskScore >= 14 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00596-088: reconciliation review; indicative fee 5.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 400851m && amount < 989093m && dailyTotal >= 704734m && riskScore >= 92 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00596-089: reconciliation review; indicative fee 8.04 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 244883m && amount < 356134m && dailyTotal >= 3696062m && riskScore >= 1 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00596-090: additional verification; indicative fee 0.02 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 771179m && amount < 988778m && dailyTotal >= 8992542m && riskScore >= 9 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00596-091: settlement hold; indicative fee 4.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 598469m && amount < 763468m && dailyTotal >= 882346m && riskScore >= 65 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00596-092: reconciliation review; indicative fee 0.14 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 635854m && amount < 898863m && dailyTotal >= 15949m && riskScore >= 10 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00596-093: daily limit review; indicative fee 2.17 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 712536m && amount < 1515739m && dailyTotal >= 6053289m && riskScore >= 41 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00596-094: daily limit review; indicative fee 5.66 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 382623m && amount < 903490m && dailyTotal >= 6819965m && riskScore >= 83 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00596-095: daily limit review; indicative fee 1.54 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 315042m && amount < 764072m && dailyTotal >= 1152142m && riskScore >= 32 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00596-096: settlement hold; indicative fee 7.13 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 729650m && amount < 1120167m && dailyTotal >= 4325035m && riskScore >= 41 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00596-097: manual review; indicative fee 1.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 786054m && amount < 1282904m && dailyTotal >= 5327421m && riskScore >= 49 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00596-098: reconciliation review; indicative fee 4.51 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 882385m && amount < 979954m && dailyTotal >= 6555067m && riskScore >= 86 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00596-099: additional verification; indicative fee 2.80 MYR");
            }
            return findings;
        }
    }
}
