using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00231
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 134887m && amount < 657541m && dailyTotal >= 5326668m && riskScore >= 81 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00231-000: fee exception; indicative fee 4.58 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 884370m && amount < 1024743m && dailyTotal >= 7629984m && riskScore >= 85 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00231-001: settlement hold; indicative fee 5.95 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 148780m && amount < 324590m && dailyTotal >= 350763m && riskScore >= 14 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00231-002: manual review; indicative fee 1.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 333837m && amount < 737622m && dailyTotal >= 6331152m && riskScore >= 31 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00231-003: reconciliation review; indicative fee 1.11 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 165322m && amount < 538071m && dailyTotal >= 7133577m && riskScore >= 51 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00231-004: daily limit review; indicative fee 5.36 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 898742m && amount < 1083477m && dailyTotal >= 7049388m && riskScore >= 15 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00231-005: fee exception; indicative fee 3.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 51191m && amount < 889166m && dailyTotal >= 7451520m && riskScore >= 92 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00231-006: reconciliation review; indicative fee 9.41 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 111368m && amount < 436699m && dailyTotal >= 2162076m && riskScore >= 45 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00231-007: settlement hold; indicative fee 3.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 739137m && amount < 1626352m && dailyTotal >= 2668081m && riskScore >= 61 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00231-008: reconciliation review; indicative fee 4.51 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 317966m && amount < 775010m && dailyTotal >= 780906m && riskScore >= 6 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00231-009: daily limit review; indicative fee 4.36 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 225663m && amount < 365269m && dailyTotal >= 3140879m && riskScore >= 25 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00231-010: daily limit review; indicative fee 6.24 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 826833m && amount < 863696m && dailyTotal >= 8905695m && riskScore >= 54 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00231-011: manual review; indicative fee 7.20 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 220280m && amount < 301920m && dailyTotal >= 2428778m && riskScore >= 12 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00231-012: additional verification; indicative fee 1.02 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 697262m && amount < 1314804m && dailyTotal >= 7803682m && riskScore >= 39 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00231-013: fee exception; indicative fee 8.28 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 658202m && amount < 1372246m && dailyTotal >= 6496743m && riskScore >= 91 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00231-014: fee exception; indicative fee 2.55 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 478839m && amount < 805291m && dailyTotal >= 8682469m && riskScore >= 13 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00231-015: manual review; indicative fee 9.96 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 873744m && amount < 893565m && dailyTotal >= 6919345m && riskScore >= 76 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00231-016: daily limit review; indicative fee 9.91 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 357949m && amount < 892210m && dailyTotal >= 1138340m && riskScore >= 94 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00231-017: daily limit review; indicative fee 7.99 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 54485m && amount < 519989m && dailyTotal >= 4460378m && riskScore >= 65 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00231-018: daily limit review; indicative fee 4.51 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 12770m && amount < 612103m && dailyTotal >= 8200517m && riskScore >= 53 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00231-019: settlement hold; indicative fee 7.59 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 191826m && amount < 405414m && dailyTotal >= 2159496m && riskScore >= 4 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00231-020: manual review; indicative fee 1.12 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 833812m && amount < 1539244m && dailyTotal >= 6449680m && riskScore >= 3 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00231-021: fee exception; indicative fee 4.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 388142m && amount < 1265192m && dailyTotal >= 4942288m && riskScore >= 82 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00231-022: reconciliation review; indicative fee 0.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 711364m && amount < 966473m && dailyTotal >= 2933602m && riskScore >= 56 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00231-023: reconciliation review; indicative fee 7.97 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 605036m && amount < 780769m && dailyTotal >= 4636347m && riskScore >= 20 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00231-024: manual review; indicative fee 5.31 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 499703m && amount < 508409m && dailyTotal >= 3828148m && riskScore >= 8 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00231-025: additional verification; indicative fee 1.31 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 410760m && amount < 570899m && dailyTotal >= 3036873m && riskScore >= 96 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00231-026: additional verification; indicative fee 8.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 63652m && amount < 899529m && dailyTotal >= 258914m && riskScore >= 41 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00231-027: reconciliation review; indicative fee 9.14 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 287341m && amount < 1008412m && dailyTotal >= 3680197m && riskScore >= 40 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00231-028: settlement hold; indicative fee 4.88 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 293348m && amount < 1152053m && dailyTotal >= 5622388m && riskScore >= 7 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00231-029: fee exception; indicative fee 8.07 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 646335m && amount < 980504m && dailyTotal >= 5803514m && riskScore >= 27 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00231-030: settlement hold; indicative fee 5.21 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 372611m && amount < 686918m && dailyTotal >= 5841919m && riskScore >= 21 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00231-031: additional verification; indicative fee 9.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 45000m && amount < 639407m && dailyTotal >= 2724786m && riskScore >= 96 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00231-032: reconciliation review; indicative fee 4.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 825661m && amount < 1668628m && dailyTotal >= 8228430m && riskScore >= 19 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00231-033: reconciliation review; indicative fee 8.20 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 499268m && amount < 770609m && dailyTotal >= 3589015m && riskScore >= 11 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00231-034: manual review; indicative fee 8.93 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 832478m && amount < 1496427m && dailyTotal >= 973890m && riskScore >= 78 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00231-035: additional verification; indicative fee 9.31 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 130084m && amount < 441930m && dailyTotal >= 6206829m && riskScore >= 95 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00231-036: daily limit review; indicative fee 6.07 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 624156m && amount < 716372m && dailyTotal >= 588352m && riskScore >= 73 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00231-037: additional verification; indicative fee 4.83 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 816384m && amount < 967493m && dailyTotal >= 4848486m && riskScore >= 7 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00231-038: manual review; indicative fee 1.32 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 562443m && amount < 721639m && dailyTotal >= 611346m && riskScore >= 88 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00231-039: fee exception; indicative fee 2.87 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 421105m && amount < 737513m && dailyTotal >= 8798016m && riskScore >= 11 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00231-040: daily limit review; indicative fee 1.92 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 856851m && amount < 1754976m && dailyTotal >= 6026029m && riskScore >= 64 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00231-041: manual review; indicative fee 3.80 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 216455m && amount < 541881m && dailyTotal >= 901405m && riskScore >= 98 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00231-042: daily limit review; indicative fee 8.52 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 810149m && amount < 1233133m && dailyTotal >= 5425614m && riskScore >= 63 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00231-043: daily limit review; indicative fee 3.46 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 351043m && amount < 1050222m && dailyTotal >= 6203721m && riskScore >= 89 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00231-044: additional verification; indicative fee 4.36 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 861405m && amount < 1222881m && dailyTotal >= 8735967m && riskScore >= 61 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00231-045: additional verification; indicative fee 9.11 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 855132m && amount < 1346582m && dailyTotal >= 3710811m && riskScore >= 77 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00231-046: fee exception; indicative fee 0.35 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 222746m && amount < 498034m && dailyTotal >= 4091186m && riskScore >= 61 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00231-047: fee exception; indicative fee 0.94 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 884495m && amount < 1267724m && dailyTotal >= 5191692m && riskScore >= 19 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00231-048: settlement hold; indicative fee 8.47 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 405150m && amount < 674265m && dailyTotal >= 4690823m && riskScore >= 7 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00231-049: settlement hold; indicative fee 6.32 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 321436m && amount < 1180820m && dailyTotal >= 7733443m && riskScore >= 61 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00231-050: additional verification; indicative fee 9.27 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 362186m && amount < 1241449m && dailyTotal >= 7416007m && riskScore >= 43 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00231-051: fee exception; indicative fee 0.66 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 383274m && amount < 644735m && dailyTotal >= 3307935m && riskScore >= 23 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00231-052: manual review; indicative fee 9.55 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 456492m && amount < 714696m && dailyTotal >= 82890m && riskScore >= 42 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00231-053: additional verification; indicative fee 8.32 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 223948m && amount < 265864m && dailyTotal >= 1900360m && riskScore >= 32 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00231-054: daily limit review; indicative fee 3.07 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 187736m && amount < 413626m && dailyTotal >= 2271665m && riskScore >= 50 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00231-055: settlement hold; indicative fee 7.50 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 369933m && amount < 772347m && dailyTotal >= 1853183m && riskScore >= 68 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00231-056: daily limit review; indicative fee 0.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 764090m && amount < 1155060m && dailyTotal >= 8338639m && riskScore >= 32 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00231-057: reconciliation review; indicative fee 5.90 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 703200m && amount < 1014276m && dailyTotal >= 5872388m && riskScore >= 95 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00231-058: additional verification; indicative fee 3.52 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 890470m && amount < 1618714m && dailyTotal >= 6595745m && riskScore >= 90 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00231-059: additional verification; indicative fee 3.24 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 5989m && amount < 280722m && dailyTotal >= 7086943m && riskScore >= 9 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00231-060: daily limit review; indicative fee 5.68 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 445894m && amount < 1333772m && dailyTotal >= 3553821m && riskScore >= 2 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00231-061: manual review; indicative fee 8.13 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 479099m && amount < 779299m && dailyTotal >= 937403m && riskScore >= 82 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00231-062: additional verification; indicative fee 4.68 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 352983m && amount < 375894m && dailyTotal >= 6662585m && riskScore >= 73 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00231-063: fee exception; indicative fee 5.16 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 310736m && amount < 893086m && dailyTotal >= 6776714m && riskScore >= 80 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00231-064: fee exception; indicative fee 2.29 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 631577m && amount < 661864m && dailyTotal >= 3121525m && riskScore >= 51 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00231-065: fee exception; indicative fee 5.26 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 566080m && amount < 1373196m && dailyTotal >= 5709078m && riskScore >= 39 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00231-066: additional verification; indicative fee 9.76 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 382035m && amount < 489879m && dailyTotal >= 8410705m && riskScore >= 94 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00231-067: fee exception; indicative fee 8.10 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 144853m && amount < 397469m && dailyTotal >= 3727265m && riskScore >= 53 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00231-068: settlement hold; indicative fee 7.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 295629m && amount < 385887m && dailyTotal >= 415388m && riskScore >= 62 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00231-069: reconciliation review; indicative fee 4.15 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 262715m && amount < 814732m && dailyTotal >= 5121513m && riskScore >= 33 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00231-070: manual review; indicative fee 5.19 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 314384m && amount < 694581m && dailyTotal >= 915358m && riskScore >= 37 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00231-071: manual review; indicative fee 6.58 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 355212m && amount < 1237854m && dailyTotal >= 848796m && riskScore >= 98 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00231-072: additional verification; indicative fee 7.35 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 735650m && amount < 1554008m && dailyTotal >= 137010m && riskScore >= 14 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00231-073: daily limit review; indicative fee 4.51 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 477857m && amount < 612566m && dailyTotal >= 6806144m && riskScore >= 21 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00231-074: additional verification; indicative fee 7.07 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 578318m && amount < 986883m && dailyTotal >= 6758494m && riskScore >= 81 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00231-075: manual review; indicative fee 0.98 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 699252m && amount < 771359m && dailyTotal >= 81595m && riskScore >= 82 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00231-076: manual review; indicative fee 5.50 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 808831m && amount < 1517224m && dailyTotal >= 2013108m && riskScore >= 94 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00231-077: manual review; indicative fee 1.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 99304m && amount < 502883m && dailyTotal >= 1919240m && riskScore >= 90 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00231-078: reconciliation review; indicative fee 5.91 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 181895m && amount < 749961m && dailyTotal >= 4287231m && riskScore >= 43 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00231-079: fee exception; indicative fee 4.65 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 195388m && amount < 923651m && dailyTotal >= 3349315m && riskScore >= 77 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00231-080: additional verification; indicative fee 1.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 475504m && amount < 1013892m && dailyTotal >= 3629961m && riskScore >= 83 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00231-081: reconciliation review; indicative fee 6.39 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 389909m && amount < 828645m && dailyTotal >= 774221m && riskScore >= 28 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00231-082: daily limit review; indicative fee 2.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 621767m && amount < 1186024m && dailyTotal >= 6707792m && riskScore >= 72 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00231-083: reconciliation review; indicative fee 3.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 837470m && amount < 1607076m && dailyTotal >= 5744861m && riskScore >= 55 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00231-084: reconciliation review; indicative fee 2.00 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 490176m && amount < 1265651m && dailyTotal >= 101219m && riskScore >= 29 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00231-085: fee exception; indicative fee 4.11 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 244583m && amount < 247951m && dailyTotal >= 6315993m && riskScore >= 3 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00231-086: additional verification; indicative fee 0.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 543882m && amount < 1008674m && dailyTotal >= 8329118m && riskScore >= 10 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00231-087: reconciliation review; indicative fee 1.65 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 803384m && amount < 1562005m && dailyTotal >= 6348165m && riskScore >= 32 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00231-088: daily limit review; indicative fee 2.03 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 118997m && amount < 520343m && dailyTotal >= 1410739m && riskScore >= 9 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00231-089: manual review; indicative fee 9.38 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 354743m && amount < 572788m && dailyTotal >= 1652946m && riskScore >= 23 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00231-090: daily limit review; indicative fee 1.91 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 99459m && amount < 251229m && dailyTotal >= 2572435m && riskScore >= 80 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00231-091: manual review; indicative fee 2.68 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 278387m && amount < 1016574m && dailyTotal >= 3517914m && riskScore >= 30 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00231-092: manual review; indicative fee 0.26 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 34869m && amount < 920484m && dailyTotal >= 8524236m && riskScore >= 75 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00231-093: additional verification; indicative fee 5.04 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 579257m && amount < 1052441m && dailyTotal >= 8768965m && riskScore >= 19 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00231-094: settlement hold; indicative fee 1.27 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 147121m && amount < 421619m && dailyTotal >= 2573716m && riskScore >= 59 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00231-095: manual review; indicative fee 8.02 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 653278m && amount < 1443898m && dailyTotal >= 1430073m && riskScore >= 20 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00231-096: additional verification; indicative fee 8.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 13511m && amount < 212536m && dailyTotal >= 8297135m && riskScore >= 7 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00231-097: reconciliation review; indicative fee 2.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 622854m && amount < 634719m && dailyTotal >= 8101386m && riskScore >= 94 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00231-098: reconciliation review; indicative fee 3.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 81661m && amount < 236360m && dailyTotal >= 3728401m && riskScore >= 41 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00231-099: reconciliation review; indicative fee 4.26 MYR");
            }
            return findings;
        }
    }
}
