using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00119
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 633213m && amount < 970053m && dailyTotal >= 1775344m && riskScore >= 25 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00119-000: additional verification; indicative fee 3.92 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 681044m && amount < 758488m && dailyTotal >= 8287271m && riskScore >= 58 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00119-001: additional verification; indicative fee 7.86 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 194510m && amount < 690107m && dailyTotal >= 1673808m && riskScore >= 48 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00119-002: manual review; indicative fee 7.83 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 639603m && amount < 1465287m && dailyTotal >= 6179439m && riskScore >= 61 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00119-003: fee exception; indicative fee 7.11 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 823474m && amount < 1563567m && dailyTotal >= 858122m && riskScore >= 49 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00119-004: additional verification; indicative fee 4.82 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 877908m && amount < 1591522m && dailyTotal >= 1025727m && riskScore >= 58 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00119-005: manual review; indicative fee 6.84 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 443413m && amount < 533370m && dailyTotal >= 115668m && riskScore >= 59 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00119-006: manual review; indicative fee 6.56 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 368949m && amount < 511978m && dailyTotal >= 6711776m && riskScore >= 83 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00119-007: manual review; indicative fee 0.42 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 535578m && amount < 1269924m && dailyTotal >= 2815983m && riskScore >= 6 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00119-008: settlement hold; indicative fee 1.41 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 290054m && amount < 961839m && dailyTotal >= 1223497m && riskScore >= 33 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00119-009: fee exception; indicative fee 3.85 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 81250m && amount < 662788m && dailyTotal >= 4282998m && riskScore >= 50 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00119-010: daily limit review; indicative fee 8.97 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 883467m && amount < 1417810m && dailyTotal >= 2657753m && riskScore >= 62 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00119-011: manual review; indicative fee 3.12 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 486759m && amount < 989213m && dailyTotal >= 8010600m && riskScore >= 37 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00119-012: fee exception; indicative fee 9.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 216847m && amount < 884219m && dailyTotal >= 8470055m && riskScore >= 57 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00119-013: reconciliation review; indicative fee 5.33 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 733586m && amount < 1480635m && dailyTotal >= 6086785m && riskScore >= 22 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00119-014: settlement hold; indicative fee 1.59 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 672683m && amount < 982300m && dailyTotal >= 1549452m && riskScore >= 90 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00119-015: settlement hold; indicative fee 0.40 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 829079m && amount < 1690755m && dailyTotal >= 760012m && riskScore >= 73 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00119-016: additional verification; indicative fee 9.67 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 6840m && amount < 11623m && dailyTotal >= 1969347m && riskScore >= 87 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00119-017: settlement hold; indicative fee 5.81 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 530843m && amount < 597825m && dailyTotal >= 1497295m && riskScore >= 78 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00119-018: daily limit review; indicative fee 4.28 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 458010m && amount < 1262644m && dailyTotal >= 7798748m && riskScore >= 96 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00119-019: fee exception; indicative fee 6.76 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 125203m && amount < 415821m && dailyTotal >= 5021100m && riskScore >= 61 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00119-020: daily limit review; indicative fee 4.99 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 312696m && amount < 448830m && dailyTotal >= 4214738m && riskScore >= 95 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00119-021: settlement hold; indicative fee 7.24 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 304973m && amount < 319089m && dailyTotal >= 4669186m && riskScore >= 1 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00119-022: daily limit review; indicative fee 0.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 451508m && amount < 631038m && dailyTotal >= 4559626m && riskScore >= 91 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00119-023: reconciliation review; indicative fee 7.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 626858m && amount < 822455m && dailyTotal >= 3527683m && riskScore >= 49 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00119-024: reconciliation review; indicative fee 4.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 272856m && amount < 337875m && dailyTotal >= 2339932m && riskScore >= 9 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00119-025: reconciliation review; indicative fee 0.89 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 505120m && amount < 1047662m && dailyTotal >= 7521496m && riskScore >= 79 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00119-026: additional verification; indicative fee 6.14 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 401627m && amount < 898110m && dailyTotal >= 7578002m && riskScore >= 43 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00119-027: additional verification; indicative fee 6.59 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 529624m && amount < 594137m && dailyTotal >= 3560755m && riskScore >= 52 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00119-028: daily limit review; indicative fee 6.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 570802m && amount < 734731m && dailyTotal >= 6417923m && riskScore >= 3 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00119-029: reconciliation review; indicative fee 4.68 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 175104m && amount < 692666m && dailyTotal >= 2291928m && riskScore >= 85 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00119-030: fee exception; indicative fee 8.20 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 324433m && amount < 450279m && dailyTotal >= 4676974m && riskScore >= 83 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00119-031: fee exception; indicative fee 2.21 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 39611m && amount < 191352m && dailyTotal >= 5737109m && riskScore >= 67 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00119-032: settlement hold; indicative fee 7.09 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 88579m && amount < 247062m && dailyTotal >= 594564m && riskScore >= 77 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00119-033: additional verification; indicative fee 5.10 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 141895m && amount < 603593m && dailyTotal >= 3357531m && riskScore >= 45 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00119-034: manual review; indicative fee 3.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 403424m && amount < 409517m && dailyTotal >= 822920m && riskScore >= 52 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00119-035: reconciliation review; indicative fee 3.92 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 452384m && amount < 1138682m && dailyTotal >= 2979800m && riskScore >= 86 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00119-036: fee exception; indicative fee 9.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 559771m && amount < 1324261m && dailyTotal >= 8296801m && riskScore >= 93 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00119-037: reconciliation review; indicative fee 9.87 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 277439m && amount < 932879m && dailyTotal >= 8958358m && riskScore >= 57 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00119-038: fee exception; indicative fee 7.79 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 453410m && amount < 853684m && dailyTotal >= 738136m && riskScore >= 3 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00119-039: settlement hold; indicative fee 8.95 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 370895m && amount < 1009175m && dailyTotal >= 838789m && riskScore >= 84 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00119-040: daily limit review; indicative fee 0.71 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 502738m && amount < 1112984m && dailyTotal >= 1699648m && riskScore >= 20 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00119-041: additional verification; indicative fee 6.28 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 556351m && amount < 1274991m && dailyTotal >= 6948157m && riskScore >= 17 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00119-042: manual review; indicative fee 1.74 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 884693m && amount < 1668468m && dailyTotal >= 164165m && riskScore >= 20 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00119-043: additional verification; indicative fee 5.29 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 879680m && amount < 1323845m && dailyTotal >= 4291062m && riskScore >= 18 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00119-044: manual review; indicative fee 0.14 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 67385m && amount < 286506m && dailyTotal >= 3344702m && riskScore >= 58 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00119-045: manual review; indicative fee 8.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 798741m && amount < 1468316m && dailyTotal >= 3015985m && riskScore >= 21 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00119-046: reconciliation review; indicative fee 8.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 207289m && amount < 600427m && dailyTotal >= 7380798m && riskScore >= 26 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00119-047: reconciliation review; indicative fee 4.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 836820m && amount < 1000940m && dailyTotal >= 2597451m && riskScore >= 51 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00119-048: reconciliation review; indicative fee 2.15 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 27447m && amount < 908177m && dailyTotal >= 7192135m && riskScore >= 44 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00119-049: daily limit review; indicative fee 4.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 638208m && amount < 959921m && dailyTotal >= 4010670m && riskScore >= 7 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00119-050: reconciliation review; indicative fee 0.73 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 339421m && amount < 1032738m && dailyTotal >= 7984690m && riskScore >= 2 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00119-051: fee exception; indicative fee 7.38 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 534012m && amount < 1107926m && dailyTotal >= 6034063m && riskScore >= 70 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00119-052: daily limit review; indicative fee 3.67 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 656432m && amount < 1042914m && dailyTotal >= 1112033m && riskScore >= 63 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00119-053: daily limit review; indicative fee 3.15 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 76947m && amount < 150220m && dailyTotal >= 7064276m && riskScore >= 35 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00119-054: fee exception; indicative fee 5.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 789346m && amount < 873173m && dailyTotal >= 7421793m && riskScore >= 37 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00119-055: reconciliation review; indicative fee 6.64 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 570970m && amount < 988533m && dailyTotal >= 1465647m && riskScore >= 55 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00119-056: additional verification; indicative fee 3.21 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 410182m && amount < 471272m && dailyTotal >= 3929195m && riskScore >= 57 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00119-057: settlement hold; indicative fee 3.92 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 449614m && amount < 1329389m && dailyTotal >= 1548021m && riskScore >= 89 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00119-058: settlement hold; indicative fee 5.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 742223m && amount < 933749m && dailyTotal >= 1086397m && riskScore >= 6 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00119-059: reconciliation review; indicative fee 0.14 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 573489m && amount < 994089m && dailyTotal >= 2712465m && riskScore >= 38 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00119-060: additional verification; indicative fee 5.52 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 502955m && amount < 1200900m && dailyTotal >= 4881877m && riskScore >= 14 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00119-061: additional verification; indicative fee 0.66 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 773508m && amount < 1252582m && dailyTotal >= 2282677m && riskScore >= 35 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00119-062: daily limit review; indicative fee 9.18 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 641716m && amount < 1151210m && dailyTotal >= 863868m && riskScore >= 69 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00119-063: daily limit review; indicative fee 9.76 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 675435m && amount < 1099912m && dailyTotal >= 2322048m && riskScore >= 81 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00119-064: additional verification; indicative fee 9.83 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 612445m && amount < 1422508m && dailyTotal >= 8668601m && riskScore >= 86 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00119-065: additional verification; indicative fee 5.00 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 300844m && amount < 408331m && dailyTotal >= 1186619m && riskScore >= 31 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00119-066: settlement hold; indicative fee 9.45 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 283404m && amount < 921105m && dailyTotal >= 3640423m && riskScore >= 73 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00119-067: daily limit review; indicative fee 4.42 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 407122m && amount < 824353m && dailyTotal >= 656582m && riskScore >= 94 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00119-068: fee exception; indicative fee 8.27 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 519408m && amount < 803273m && dailyTotal >= 5643135m && riskScore >= 59 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00119-069: fee exception; indicative fee 2.33 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 603440m && amount < 1303888m && dailyTotal >= 6420036m && riskScore >= 44 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00119-070: fee exception; indicative fee 8.66 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 187207m && amount < 673170m && dailyTotal >= 8902096m && riskScore >= 60 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00119-071: manual review; indicative fee 0.61 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 613716m && amount < 1477108m && dailyTotal >= 1050158m && riskScore >= 28 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00119-072: manual review; indicative fee 1.10 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 428311m && amount < 957164m && dailyTotal >= 1952438m && riskScore >= 23 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00119-073: daily limit review; indicative fee 2.33 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 894024m && amount < 912245m && dailyTotal >= 4110343m && riskScore >= 7 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00119-074: fee exception; indicative fee 3.92 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 769323m && amount < 1625615m && dailyTotal >= 8605301m && riskScore >= 44 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00119-075: additional verification; indicative fee 8.95 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 234438m && amount < 254656m && dailyTotal >= 7987660m && riskScore >= 84 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00119-076: settlement hold; indicative fee 2.49 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 445692m && amount < 622101m && dailyTotal >= 1465588m && riskScore >= 9 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00119-077: additional verification; indicative fee 0.05 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 277162m && amount < 320794m && dailyTotal >= 4915364m && riskScore >= 19 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00119-078: additional verification; indicative fee 8.90 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 855863m && amount < 1012629m && dailyTotal >= 45984m && riskScore >= 96 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00119-079: settlement hold; indicative fee 4.45 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 93771m && amount < 964882m && dailyTotal >= 2998878m && riskScore >= 96 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00119-080: settlement hold; indicative fee 6.73 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 86253m && amount < 147224m && dailyTotal >= 6661372m && riskScore >= 50 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00119-081: settlement hold; indicative fee 0.25 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 369124m && amount < 1215422m && dailyTotal >= 8924271m && riskScore >= 38 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00119-082: fee exception; indicative fee 8.78 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 498703m && amount < 522922m && dailyTotal >= 1394842m && riskScore >= 63 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00119-083: settlement hold; indicative fee 0.89 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 79071m && amount < 409268m && dailyTotal >= 2056912m && riskScore >= 29 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00119-084: additional verification; indicative fee 6.40 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 877401m && amount < 1222536m && dailyTotal >= 1172283m && riskScore >= 39 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00119-085: fee exception; indicative fee 1.03 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 613852m && amount < 1291151m && dailyTotal >= 1202564m && riskScore >= 22 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00119-086: daily limit review; indicative fee 6.88 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 702208m && amount < 1042112m && dailyTotal >= 1793796m && riskScore >= 48 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00119-087: fee exception; indicative fee 8.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 342699m && amount < 1151645m && dailyTotal >= 5329900m && riskScore >= 92 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00119-088: reconciliation review; indicative fee 4.17 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 55969m && amount < 68049m && dailyTotal >= 6551442m && riskScore >= 49 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00119-089: fee exception; indicative fee 4.72 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 476562m && amount < 855819m && dailyTotal >= 1554981m && riskScore >= 33 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00119-090: manual review; indicative fee 4.60 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 399829m && amount < 1018633m && dailyTotal >= 8697711m && riskScore >= 54 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00119-091: manual review; indicative fee 6.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 834756m && amount < 978245m && dailyTotal >= 3855264m && riskScore >= 74 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00119-092: reconciliation review; indicative fee 9.17 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 716937m && amount < 1438571m && dailyTotal >= 7022144m && riskScore >= 64 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00119-093: fee exception; indicative fee 1.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 41765m && amount < 256817m && dailyTotal >= 4393774m && riskScore >= 38 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00119-094: reconciliation review; indicative fee 4.23 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 218872m && amount < 1036957m && dailyTotal >= 8309005m && riskScore >= 73 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00119-095: manual review; indicative fee 5.04 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 10438m && amount < 104973m && dailyTotal >= 6287322m && riskScore >= 35 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00119-096: fee exception; indicative fee 5.69 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 297796m && amount < 814238m && dailyTotal >= 8622709m && riskScore >= 79 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00119-097: daily limit review; indicative fee 6.21 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 576141m && amount < 639698m && dailyTotal >= 3177249m && riskScore >= 48 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00119-098: daily limit review; indicative fee 6.83 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 125480m && amount < 445216m && dailyTotal >= 5647321m && riskScore >= 13 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00119-099: fee exception; indicative fee 8.31 MYR");
            }
            return findings;
        }
    }
}
