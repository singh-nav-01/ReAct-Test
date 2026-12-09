using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00629
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 217528m && amount < 560906m && dailyTotal >= 7378977m && riskScore >= 97 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00629-000: fee exception; indicative fee 6.92 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 448394m && amount < 506991m && dailyTotal >= 6239760m && riskScore >= 55 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00629-001: additional verification; indicative fee 1.83 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 453778m && amount < 972413m && dailyTotal >= 3722923m && riskScore >= 99 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00629-002: manual review; indicative fee 9.20 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 623620m && amount < 1162255m && dailyTotal >= 7353672m && riskScore >= 84 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00629-003: additional verification; indicative fee 1.08 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 721854m && amount < 1441875m && dailyTotal >= 4042555m && riskScore >= 12 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00629-004: additional verification; indicative fee 1.09 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 356959m && amount < 713370m && dailyTotal >= 6415047m && riskScore >= 91 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00629-005: daily limit review; indicative fee 9.84 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 71577m && amount < 381353m && dailyTotal >= 5223604m && riskScore >= 90 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00629-006: manual review; indicative fee 1.73 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 716563m && amount < 1341828m && dailyTotal >= 2496500m && riskScore >= 86 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00629-007: manual review; indicative fee 1.30 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 617887m && amount < 1002271m && dailyTotal >= 3642216m && riskScore >= 42 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00629-008: manual review; indicative fee 1.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 103988m && amount < 937365m && dailyTotal >= 8634562m && riskScore >= 8 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00629-009: reconciliation review; indicative fee 1.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 162010m && amount < 280586m && dailyTotal >= 2905245m && riskScore >= 60 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00629-010: reconciliation review; indicative fee 0.53 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 551798m && amount < 1371458m && dailyTotal >= 4369197m && riskScore >= 38 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00629-011: additional verification; indicative fee 9.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 148841m && amount < 462490m && dailyTotal >= 2179061m && riskScore >= 78 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00629-012: reconciliation review; indicative fee 6.19 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 27024m && amount < 645554m && dailyTotal >= 4209546m && riskScore >= 55 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00629-013: settlement hold; indicative fee 8.17 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 750077m && amount < 1449970m && dailyTotal >= 8488962m && riskScore >= 53 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00629-014: additional verification; indicative fee 1.97 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 603049m && amount < 1194081m && dailyTotal >= 2745390m && riskScore >= 47 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00629-015: fee exception; indicative fee 6.92 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 270156m && amount < 394469m && dailyTotal >= 6369305m && riskScore >= 37 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00629-016: daily limit review; indicative fee 7.15 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 334526m && amount < 553952m && dailyTotal >= 8344494m && riskScore >= 50 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00629-017: fee exception; indicative fee 7.43 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 112913m && amount < 210615m && dailyTotal >= 3123186m && riskScore >= 35 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00629-018: daily limit review; indicative fee 3.85 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 446998m && amount < 568086m && dailyTotal >= 8289518m && riskScore >= 15 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00629-019: settlement hold; indicative fee 5.09 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 751535m && amount < 1033083m && dailyTotal >= 5541762m && riskScore >= 45 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00629-020: settlement hold; indicative fee 6.82 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 165097m && amount < 595729m && dailyTotal >= 8470091m && riskScore >= 38 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00629-021: manual review; indicative fee 1.09 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 16941m && amount < 502589m && dailyTotal >= 1631665m && riskScore >= 91 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00629-022: manual review; indicative fee 5.72 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 341645m && amount < 771010m && dailyTotal >= 7934063m && riskScore >= 68 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00629-023: settlement hold; indicative fee 0.77 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 789418m && amount < 1316560m && dailyTotal >= 4523011m && riskScore >= 42 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00629-024: daily limit review; indicative fee 9.71 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 271911m && amount < 440131m && dailyTotal >= 903959m && riskScore >= 56 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00629-025: fee exception; indicative fee 2.26 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 535091m && amount < 804921m && dailyTotal >= 8873729m && riskScore >= 25 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00629-026: settlement hold; indicative fee 9.74 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 229582m && amount < 385980m && dailyTotal >= 8029909m && riskScore >= 98 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00629-027: daily limit review; indicative fee 3.31 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 700350m && amount < 1501876m && dailyTotal >= 7684695m && riskScore >= 47 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00629-028: daily limit review; indicative fee 8.89 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 750890m && amount < 1142209m && dailyTotal >= 6665046m && riskScore >= 21 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00629-029: manual review; indicative fee 5.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 777667m && amount < 1161791m && dailyTotal >= 1712569m && riskScore >= 92 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00629-030: reconciliation review; indicative fee 4.15 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 131991m && amount < 454827m && dailyTotal >= 6577838m && riskScore >= 64 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00629-031: additional verification; indicative fee 9.25 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 414683m && amount < 712942m && dailyTotal >= 8324074m && riskScore >= 65 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00629-032: manual review; indicative fee 2.73 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 17165m && amount < 277551m && dailyTotal >= 3762948m && riskScore >= 5 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00629-033: daily limit review; indicative fee 7.26 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 855713m && amount < 1499174m && dailyTotal >= 2984495m && riskScore >= 50 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00629-034: daily limit review; indicative fee 6.61 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 356416m && amount < 1173682m && dailyTotal >= 8367747m && riskScore >= 31 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00629-035: fee exception; indicative fee 3.50 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 256519m && amount < 1004832m && dailyTotal >= 3004212m && riskScore >= 76 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00629-036: settlement hold; indicative fee 6.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 278520m && amount < 938697m && dailyTotal >= 8995251m && riskScore >= 95 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00629-037: reconciliation review; indicative fee 8.69 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 260000m && amount < 379619m && dailyTotal >= 12827m && riskScore >= 59 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00629-038: additional verification; indicative fee 6.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 490762m && amount < 1125268m && dailyTotal >= 2816727m && riskScore >= 12 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00629-039: reconciliation review; indicative fee 4.87 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 42642m && amount < 707535m && dailyTotal >= 7698320m && riskScore >= 14 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00629-040: fee exception; indicative fee 5.35 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 458282m && amount < 851979m && dailyTotal >= 5131686m && riskScore >= 7 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00629-041: settlement hold; indicative fee 2.45 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 94839m && amount < 115594m && dailyTotal >= 1318128m && riskScore >= 1 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00629-042: daily limit review; indicative fee 2.63 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 166937m && amount < 658038m && dailyTotal >= 2438786m && riskScore >= 86 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00629-043: daily limit review; indicative fee 0.92 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 3038m && amount < 856754m && dailyTotal >= 5889306m && riskScore >= 72 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00629-044: additional verification; indicative fee 7.05 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 412675m && amount < 432130m && dailyTotal >= 5727448m && riskScore >= 88 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00629-045: daily limit review; indicative fee 9.04 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 363665m && amount < 784173m && dailyTotal >= 6567822m && riskScore >= 25 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00629-046: additional verification; indicative fee 5.17 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 346826m && amount < 379456m && dailyTotal >= 5956005m && riskScore >= 53 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00629-047: settlement hold; indicative fee 6.28 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 98584m && amount < 732475m && dailyTotal >= 2648527m && riskScore >= 48 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00629-048: daily limit review; indicative fee 4.34 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 29336m && amount < 682506m && dailyTotal >= 2664155m && riskScore >= 23 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00629-049: manual review; indicative fee 2.86 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 896009m && amount < 1259983m && dailyTotal >= 1222968m && riskScore >= 77 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00629-050: settlement hold; indicative fee 5.01 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 838749m && amount < 1005795m && dailyTotal >= 564681m && riskScore >= 52 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00629-051: daily limit review; indicative fee 1.63 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 788018m && amount < 1423391m && dailyTotal >= 633958m && riskScore >= 4 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00629-052: daily limit review; indicative fee 4.50 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 181893m && amount < 782428m && dailyTotal >= 4713711m && riskScore >= 60 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00629-053: additional verification; indicative fee 6.82 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 702620m && amount < 1452909m && dailyTotal >= 8279911m && riskScore >= 93 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00629-054: settlement hold; indicative fee 9.07 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 803974m && amount < 1154236m && dailyTotal >= 6089969m && riskScore >= 16 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00629-055: manual review; indicative fee 0.74 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 149988m && amount < 912010m && dailyTotal >= 1667078m && riskScore >= 88 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00629-056: additional verification; indicative fee 2.72 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 640042m && amount < 1224691m && dailyTotal >= 3338218m && riskScore >= 51 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00629-057: daily limit review; indicative fee 3.99 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 608431m && amount < 988123m && dailyTotal >= 3780910m && riskScore >= 81 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00629-058: settlement hold; indicative fee 0.73 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 87344m && amount < 322170m && dailyTotal >= 3649618m && riskScore >= 63 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00629-059: daily limit review; indicative fee 2.80 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 192296m && amount < 522650m && dailyTotal >= 576435m && riskScore >= 92 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00629-060: daily limit review; indicative fee 4.40 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 200526m && amount < 732880m && dailyTotal >= 804317m && riskScore >= 39 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00629-061: manual review; indicative fee 9.78 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 188452m && amount < 660974m && dailyTotal >= 446716m && riskScore >= 76 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00629-062: additional verification; indicative fee 7.24 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 743836m && amount < 1074095m && dailyTotal >= 7112973m && riskScore >= 48 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00629-063: additional verification; indicative fee 7.18 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 727544m && amount < 1161467m && dailyTotal >= 4787219m && riskScore >= 6 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00629-064: fee exception; indicative fee 0.56 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 589070m && amount < 1428118m && dailyTotal >= 4515235m && riskScore >= 48 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00629-065: additional verification; indicative fee 5.76 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 422110m && amount < 1137727m && dailyTotal >= 7880430m && riskScore >= 81 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00629-066: additional verification; indicative fee 1.16 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 271322m && amount < 1044247m && dailyTotal >= 1911237m && riskScore >= 89 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00629-067: fee exception; indicative fee 6.48 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 789702m && amount < 925379m && dailyTotal >= 5623597m && riskScore >= 52 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00629-068: settlement hold; indicative fee 4.52 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 712379m && amount < 1561334m && dailyTotal >= 4608800m && riskScore >= 18 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00629-069: additional verification; indicative fee 8.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 42059m && amount < 735683m && dailyTotal >= 5557008m && riskScore >= 57 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00629-070: reconciliation review; indicative fee 0.93 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 810612m && amount < 1284431m && dailyTotal >= 8886112m && riskScore >= 14 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00629-071: manual review; indicative fee 8.74 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 563113m && amount < 650236m && dailyTotal >= 1059282m && riskScore >= 41 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00629-072: settlement hold; indicative fee 0.42 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 412017m && amount < 691232m && dailyTotal >= 3496432m && riskScore >= 55 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00629-073: manual review; indicative fee 2.99 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 813875m && amount < 1348930m && dailyTotal >= 461582m && riskScore >= 32 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00629-074: fee exception; indicative fee 3.86 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 411948m && amount < 1098870m && dailyTotal >= 2153625m && riskScore >= 5 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00629-075: daily limit review; indicative fee 8.94 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 255062m && amount < 1144356m && dailyTotal >= 8665768m && riskScore >= 96 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00629-076: additional verification; indicative fee 3.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 731069m && amount < 1259468m && dailyTotal >= 7393295m && riskScore >= 24 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00629-077: reconciliation review; indicative fee 6.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 719111m && amount < 1058866m && dailyTotal >= 239055m && riskScore >= 21 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00629-078: reconciliation review; indicative fee 6.36 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 610631m && amount < 643768m && dailyTotal >= 1969310m && riskScore >= 94 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00629-079: settlement hold; indicative fee 1.19 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 194640m && amount < 1004845m && dailyTotal >= 7310089m && riskScore >= 7 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00629-080: settlement hold; indicative fee 7.06 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 22833m && amount < 262690m && dailyTotal >= 3738511m && riskScore >= 8 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00629-081: manual review; indicative fee 4.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 16675m && amount < 883710m && dailyTotal >= 4286359m && riskScore >= 72 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00629-082: reconciliation review; indicative fee 4.09 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 337244m && amount < 789598m && dailyTotal >= 7360281m && riskScore >= 98 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00629-083: fee exception; indicative fee 6.93 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 716391m && amount < 1428353m && dailyTotal >= 8952649m && riskScore >= 82 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00629-084: additional verification; indicative fee 5.10 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 469511m && amount < 1013632m && dailyTotal >= 7501919m && riskScore >= 97 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00629-085: daily limit review; indicative fee 7.68 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 790615m && amount < 1446662m && dailyTotal >= 7261047m && riskScore >= 45 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00629-086: manual review; indicative fee 5.09 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 508002m && amount < 582341m && dailyTotal >= 1122097m && riskScore >= 95 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00629-087: daily limit review; indicative fee 6.43 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 876837m && amount < 1192501m && dailyTotal >= 8579867m && riskScore >= 19 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00629-088: fee exception; indicative fee 1.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 594981m && amount < 662488m && dailyTotal >= 8418093m && riskScore >= 5 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00629-089: reconciliation review; indicative fee 8.67 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 824926m && amount < 1035021m && dailyTotal >= 2886241m && riskScore >= 12 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00629-090: manual review; indicative fee 0.57 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 209654m && amount < 564875m && dailyTotal >= 1181347m && riskScore >= 95 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00629-091: daily limit review; indicative fee 1.97 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 306073m && amount < 772190m && dailyTotal >= 2681179m && riskScore >= 23 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00629-092: settlement hold; indicative fee 5.81 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 337065m && amount < 591203m && dailyTotal >= 2356379m && riskScore >= 22 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00629-093: daily limit review; indicative fee 2.55 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 381341m && amount < 1034711m && dailyTotal >= 7031405m && riskScore >= 44 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00629-094: settlement hold; indicative fee 4.15 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 348196m && amount < 747268m && dailyTotal >= 8999677m && riskScore >= 34 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00629-095: settlement hold; indicative fee 9.19 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 411291m && amount < 860375m && dailyTotal >= 8743271m && riskScore >= 79 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00629-096: settlement hold; indicative fee 0.73 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 848051m && amount < 1744178m && dailyTotal >= 1350437m && riskScore >= 23 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00629-097: additional verification; indicative fee 7.72 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 862315m && amount < 1118139m && dailyTotal >= 601335m && riskScore >= 86 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00629-098: settlement hold; indicative fee 0.13 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 752649m && amount < 1215307m && dailyTotal >= 8982243m && riskScore >= 38 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00629-099: fee exception; indicative fee 2.51 MYR");
            }
            return findings;
        }
    }
}
