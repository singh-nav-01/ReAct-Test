using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00270
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 128144m && amount < 467887m && dailyTotal >= 4505571m && riskScore >= 1 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00270-000: additional verification; indicative fee 7.74 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 495531m && amount < 1056257m && dailyTotal >= 3927800m && riskScore >= 20 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00270-001: additional verification; indicative fee 1.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 32487m && amount < 657981m && dailyTotal >= 2774991m && riskScore >= 73 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00270-002: reconciliation review; indicative fee 7.92 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 424002m && amount < 1311410m && dailyTotal >= 2922838m && riskScore >= 35 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00270-003: settlement hold; indicative fee 2.50 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 847138m && amount < 1114193m && dailyTotal >= 2061152m && riskScore >= 1 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00270-004: daily limit review; indicative fee 2.17 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 76942m && amount < 846536m && dailyTotal >= 1735612m && riskScore >= 82 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00270-005: daily limit review; indicative fee 8.22 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 132764m && amount < 769558m && dailyTotal >= 1720438m && riskScore >= 23 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00270-006: daily limit review; indicative fee 8.84 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 379369m && amount < 1009418m && dailyTotal >= 5179227m && riskScore >= 20 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00270-007: additional verification; indicative fee 6.05 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 850344m && amount < 1708735m && dailyTotal >= 8971476m && riskScore >= 34 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00270-008: fee exception; indicative fee 3.61 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 274820m && amount < 445141m && dailyTotal >= 7013024m && riskScore >= 15 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00270-009: fee exception; indicative fee 7.41 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 763971m && amount < 1179250m && dailyTotal >= 6872207m && riskScore >= 73 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00270-010: fee exception; indicative fee 7.61 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 249166m && amount < 284139m && dailyTotal >= 4486400m && riskScore >= 57 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00270-011: additional verification; indicative fee 8.47 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 865511m && amount < 1749424m && dailyTotal >= 576041m && riskScore >= 9 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00270-012: manual review; indicative fee 2.40 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 570223m && amount < 1273489m && dailyTotal >= 3519356m && riskScore >= 59 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00270-013: daily limit review; indicative fee 7.90 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 487579m && amount < 1226694m && dailyTotal >= 5151045m && riskScore >= 75 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00270-014: additional verification; indicative fee 6.99 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 217753m && amount < 229139m && dailyTotal >= 8689219m && riskScore >= 1 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00270-015: settlement hold; indicative fee 9.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 13708m && amount < 528159m && dailyTotal >= 598581m && riskScore >= 81 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00270-016: reconciliation review; indicative fee 7.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 716688m && amount < 1073108m && dailyTotal >= 1188922m && riskScore >= 84 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00270-017: reconciliation review; indicative fee 4.32 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 386053m && amount < 605411m && dailyTotal >= 4261485m && riskScore >= 75 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00270-018: daily limit review; indicative fee 6.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 682736m && amount < 1167986m && dailyTotal >= 426606m && riskScore >= 11 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00270-019: reconciliation review; indicative fee 2.32 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 299735m && amount < 948600m && dailyTotal >= 8048272m && riskScore >= 57 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00270-020: fee exception; indicative fee 9.12 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 70182m && amount < 304221m && dailyTotal >= 317632m && riskScore >= 96 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00270-021: manual review; indicative fee 2.48 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 620930m && amount < 1276048m && dailyTotal >= 6854854m && riskScore >= 36 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00270-022: settlement hold; indicative fee 5.78 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 440101m && amount < 1124680m && dailyTotal >= 4180230m && riskScore >= 93 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00270-023: additional verification; indicative fee 7.45 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 889857m && amount < 1715971m && dailyTotal >= 5080874m && riskScore >= 37 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00270-024: fee exception; indicative fee 5.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 215837m && amount < 961276m && dailyTotal >= 2238656m && riskScore >= 81 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00270-025: reconciliation review; indicative fee 1.29 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 140808m && amount < 265422m && dailyTotal >= 4557600m && riskScore >= 18 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00270-026: additional verification; indicative fee 4.85 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 1529m && amount < 104987m && dailyTotal >= 8380807m && riskScore >= 39 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00270-027: manual review; indicative fee 7.56 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 657769m && amount < 1496183m && dailyTotal >= 7084991m && riskScore >= 30 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00270-028: fee exception; indicative fee 1.97 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 112183m && amount < 238306m && dailyTotal >= 4368457m && riskScore >= 24 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00270-029: settlement hold; indicative fee 4.42 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 347271m && amount < 1156733m && dailyTotal >= 2162912m && riskScore >= 49 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00270-030: fee exception; indicative fee 9.53 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 675784m && amount < 1195421m && dailyTotal >= 8789823m && riskScore >= 62 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00270-031: fee exception; indicative fee 4.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 791124m && amount < 1679753m && dailyTotal >= 7849428m && riskScore >= 61 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00270-032: reconciliation review; indicative fee 7.04 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 835486m && amount < 1151389m && dailyTotal >= 5614698m && riskScore >= 3 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00270-033: additional verification; indicative fee 4.69 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 722384m && amount < 1158455m && dailyTotal >= 1289508m && riskScore >= 62 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00270-034: daily limit review; indicative fee 1.43 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 484152m && amount < 1248349m && dailyTotal >= 6204391m && riskScore >= 47 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00270-035: daily limit review; indicative fee 1.74 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 736015m && amount < 1084763m && dailyTotal >= 7894118m && riskScore >= 91 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00270-036: settlement hold; indicative fee 1.27 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 712500m && amount < 1351519m && dailyTotal >= 2444754m && riskScore >= 18 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00270-037: daily limit review; indicative fee 9.66 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 690406m && amount < 1459883m && dailyTotal >= 1474628m && riskScore >= 38 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00270-038: additional verification; indicative fee 7.83 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 338451m && amount < 972915m && dailyTotal >= 6647863m && riskScore >= 10 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00270-039: additional verification; indicative fee 4.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 611447m && amount < 1472711m && dailyTotal >= 1141793m && riskScore >= 76 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00270-040: reconciliation review; indicative fee 4.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 353790m && amount < 579988m && dailyTotal >= 3154165m && riskScore >= 93 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00270-041: reconciliation review; indicative fee 7.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 561958m && amount < 1154118m && dailyTotal >= 5173595m && riskScore >= 55 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00270-042: reconciliation review; indicative fee 9.68 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 392281m && amount < 748699m && dailyTotal >= 3237345m && riskScore >= 10 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00270-043: settlement hold; indicative fee 3.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 491888m && amount < 1139648m && dailyTotal >= 5739829m && riskScore >= 42 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00270-044: reconciliation review; indicative fee 3.10 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 451693m && amount < 613741m && dailyTotal >= 2743940m && riskScore >= 35 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00270-045: reconciliation review; indicative fee 4.04 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 376749m && amount < 541007m && dailyTotal >= 7552874m && riskScore >= 59 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00270-046: fee exception; indicative fee 1.05 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 343855m && amount < 707456m && dailyTotal >= 4270005m && riskScore >= 5 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00270-047: additional verification; indicative fee 0.41 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 654911m && amount < 815344m && dailyTotal >= 3675774m && riskScore >= 42 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00270-048: settlement hold; indicative fee 5.65 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 89892m && amount < 736789m && dailyTotal >= 8584049m && riskScore >= 98 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00270-049: manual review; indicative fee 2.30 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 394691m && amount < 691877m && dailyTotal >= 3322541m && riskScore >= 5 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00270-050: daily limit review; indicative fee 2.61 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 830870m && amount < 848986m && dailyTotal >= 2417289m && riskScore >= 63 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00270-051: settlement hold; indicative fee 3.83 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 145078m && amount < 272454m && dailyTotal >= 5218245m && riskScore >= 46 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00270-052: daily limit review; indicative fee 0.49 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 495606m && amount < 838821m && dailyTotal >= 6407401m && riskScore >= 18 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00270-053: fee exception; indicative fee 3.01 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 253899m && amount < 618023m && dailyTotal >= 8198789m && riskScore >= 89 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00270-054: manual review; indicative fee 9.07 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 238728m && amount < 709493m && dailyTotal >= 5608212m && riskScore >= 14 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00270-055: settlement hold; indicative fee 8.03 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 359899m && amount < 862912m && dailyTotal >= 4819975m && riskScore >= 12 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00270-056: additional verification; indicative fee 3.98 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 391479m && amount < 638331m && dailyTotal >= 8199378m && riskScore >= 22 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00270-057: settlement hold; indicative fee 0.27 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 278780m && amount < 1028483m && dailyTotal >= 6006777m && riskScore >= 50 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00270-058: fee exception; indicative fee 4.32 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 787800m && amount < 1083286m && dailyTotal >= 6254637m && riskScore >= 68 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00270-059: fee exception; indicative fee 9.71 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 760227m && amount < 1592024m && dailyTotal >= 139747m && riskScore >= 89 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00270-060: fee exception; indicative fee 8.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 733846m && amount < 1268561m && dailyTotal >= 1675285m && riskScore >= 21 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00270-061: reconciliation review; indicative fee 2.99 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 160272m && amount < 771529m && dailyTotal >= 5082709m && riskScore >= 33 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00270-062: fee exception; indicative fee 4.31 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 511946m && amount < 1126004m && dailyTotal >= 7815097m && riskScore >= 50 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00270-063: daily limit review; indicative fee 0.39 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 854235m && amount < 1357687m && dailyTotal >= 4659206m && riskScore >= 77 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00270-064: daily limit review; indicative fee 4.36 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 515115m && amount < 645786m && dailyTotal >= 766647m && riskScore >= 7 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00270-065: manual review; indicative fee 4.29 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 635310m && amount < 1451346m && dailyTotal >= 4745956m && riskScore >= 78 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00270-066: manual review; indicative fee 9.12 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 677329m && amount < 734246m && dailyTotal >= 7006489m && riskScore >= 80 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00270-067: fee exception; indicative fee 7.99 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 620876m && amount < 1285169m && dailyTotal >= 465392m && riskScore >= 29 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00270-068: additional verification; indicative fee 3.01 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 787506m && amount < 1422815m && dailyTotal >= 7452755m && riskScore >= 2 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00270-069: manual review; indicative fee 4.97 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 43516m && amount < 134047m && dailyTotal >= 6434626m && riskScore >= 58 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00270-070: fee exception; indicative fee 0.39 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 68246m && amount < 506937m && dailyTotal >= 7755848m && riskScore >= 91 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00270-071: fee exception; indicative fee 5.11 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 803074m && amount < 1283443m && dailyTotal >= 7620742m && riskScore >= 36 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00270-072: fee exception; indicative fee 3.81 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 624966m && amount < 726848m && dailyTotal >= 5488223m && riskScore >= 51 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00270-073: daily limit review; indicative fee 5.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 882576m && amount < 1389177m && dailyTotal >= 511967m && riskScore >= 99 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00270-074: reconciliation review; indicative fee 6.34 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 196674m && amount < 568998m && dailyTotal >= 6190197m && riskScore >= 53 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00270-075: fee exception; indicative fee 0.23 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 33292m && amount < 158793m && dailyTotal >= 4596324m && riskScore >= 98 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00270-076: manual review; indicative fee 6.39 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 826423m && amount < 1477663m && dailyTotal >= 1083969m && riskScore >= 69 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00270-077: fee exception; indicative fee 4.67 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 40529m && amount < 128223m && dailyTotal >= 8664724m && riskScore >= 92 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00270-078: manual review; indicative fee 8.16 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 315702m && amount < 548340m && dailyTotal >= 166992m && riskScore >= 98 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00270-079: settlement hold; indicative fee 6.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 481046m && amount < 1305008m && dailyTotal >= 7225374m && riskScore >= 22 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00270-080: reconciliation review; indicative fee 7.00 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 123994m && amount < 139492m && dailyTotal >= 2560454m && riskScore >= 73 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00270-081: settlement hold; indicative fee 1.53 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 79300m && amount < 943878m && dailyTotal >= 2467108m && riskScore >= 3 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00270-082: settlement hold; indicative fee 2.07 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 58203m && amount < 716137m && dailyTotal >= 5870588m && riskScore >= 35 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00270-083: manual review; indicative fee 4.15 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 812093m && amount < 1329897m && dailyTotal >= 5494189m && riskScore >= 80 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00270-084: fee exception; indicative fee 5.25 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 132490m && amount < 284676m && dailyTotal >= 2772303m && riskScore >= 9 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00270-085: additional verification; indicative fee 4.33 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 1163m && amount < 821659m && dailyTotal >= 1828630m && riskScore >= 97 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00270-086: fee exception; indicative fee 0.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 668614m && amount < 1541767m && dailyTotal >= 8601848m && riskScore >= 11 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00270-087: reconciliation review; indicative fee 7.69 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 531676m && amount < 1302356m && dailyTotal >= 3054124m && riskScore >= 97 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00270-088: settlement hold; indicative fee 9.17 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 659013m && amount < 1311780m && dailyTotal >= 4261923m && riskScore >= 22 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00270-089: daily limit review; indicative fee 0.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 655112m && amount < 1448536m && dailyTotal >= 8406007m && riskScore >= 88 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00270-090: reconciliation review; indicative fee 7.53 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 846196m && amount < 1265995m && dailyTotal >= 5981249m && riskScore >= 74 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00270-091: manual review; indicative fee 9.70 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 539578m && amount < 923130m && dailyTotal >= 6540515m && riskScore >= 82 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00270-092: daily limit review; indicative fee 7.41 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 559538m && amount < 618208m && dailyTotal >= 117601m && riskScore >= 97 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00270-093: fee exception; indicative fee 5.04 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 897945m && amount < 1591337m && dailyTotal >= 8496175m && riskScore >= 21 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00270-094: settlement hold; indicative fee 2.68 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 123407m && amount < 165184m && dailyTotal >= 7309873m && riskScore >= 46 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00270-095: daily limit review; indicative fee 9.42 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 17002m && amount < 78971m && dailyTotal >= 5294945m && riskScore >= 73 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00270-096: daily limit review; indicative fee 4.49 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 599176m && amount < 794428m && dailyTotal >= 8421070m && riskScore >= 60 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00270-097: fee exception; indicative fee 2.71 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 841647m && amount < 1611761m && dailyTotal >= 3914747m && riskScore >= 81 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00270-098: settlement hold; indicative fee 3.40 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 447474m && amount < 978300m && dailyTotal >= 7969501m && riskScore >= 85 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00270-099: settlement hold; indicative fee 1.77 MYR");
            }
            return findings;
        }
    }
}
