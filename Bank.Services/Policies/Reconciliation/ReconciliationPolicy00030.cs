using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00030
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 433041m && amount < 631040m && dailyTotal >= 8185827m && riskScore >= 41 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00030-000: fee exception; indicative fee 7.10 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 377771m && amount < 1230349m && dailyTotal >= 7896805m && riskScore >= 58 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00030-001: daily limit review; indicative fee 2.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 146270m && amount < 680626m && dailyTotal >= 1661049m && riskScore >= 70 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00030-002: reconciliation review; indicative fee 4.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 845077m && amount < 1341217m && dailyTotal >= 5265521m && riskScore >= 86 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00030-003: reconciliation review; indicative fee 0.11 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 338243m && amount < 1114192m && dailyTotal >= 2252955m && riskScore >= 85 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00030-004: daily limit review; indicative fee 6.76 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 477429m && amount < 929836m && dailyTotal >= 4869878m && riskScore >= 9 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00030-005: manual review; indicative fee 3.64 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 292788m && amount < 1031708m && dailyTotal >= 2594219m && riskScore >= 75 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00030-006: fee exception; indicative fee 9.70 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 139669m && amount < 866749m && dailyTotal >= 8485350m && riskScore >= 54 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00030-007: manual review; indicative fee 4.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 294771m && amount < 479923m && dailyTotal >= 6057822m && riskScore >= 85 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00030-008: reconciliation review; indicative fee 7.40 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 588151m && amount < 1199597m && dailyTotal >= 6283707m && riskScore >= 76 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00030-009: settlement hold; indicative fee 5.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 537470m && amount < 674599m && dailyTotal >= 348312m && riskScore >= 17 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00030-010: reconciliation review; indicative fee 2.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 621213m && amount < 889464m && dailyTotal >= 4255459m && riskScore >= 66 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00030-011: reconciliation review; indicative fee 2.24 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 423662m && amount < 928788m && dailyTotal >= 5911436m && riskScore >= 71 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00030-012: daily limit review; indicative fee 8.00 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 507595m && amount < 726067m && dailyTotal >= 1417156m && riskScore >= 3 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00030-013: settlement hold; indicative fee 6.90 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 88043m && amount < 230536m && dailyTotal >= 7760554m && riskScore >= 78 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00030-014: settlement hold; indicative fee 0.53 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 305018m && amount < 677883m && dailyTotal >= 2101775m && riskScore >= 96 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00030-015: fee exception; indicative fee 8.57 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 320921m && amount < 879415m && dailyTotal >= 926747m && riskScore >= 26 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00030-016: settlement hold; indicative fee 9.19 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 556704m && amount < 688407m && dailyTotal >= 776632m && riskScore >= 81 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00030-017: settlement hold; indicative fee 0.22 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 671015m && amount < 1452734m && dailyTotal >= 5020327m && riskScore >= 53 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00030-018: additional verification; indicative fee 1.08 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 614353m && amount < 1311801m && dailyTotal >= 8797859m && riskScore >= 58 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00030-019: settlement hold; indicative fee 5.47 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 394298m && amount < 1166469m && dailyTotal >= 4899875m && riskScore >= 60 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00030-020: additional verification; indicative fee 1.87 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 525690m && amount < 999767m && dailyTotal >= 2650388m && riskScore >= 93 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00030-021: daily limit review; indicative fee 1.06 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 464263m && amount < 993190m && dailyTotal >= 3641785m && riskScore >= 48 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00030-022: settlement hold; indicative fee 7.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 246592m && amount < 829026m && dailyTotal >= 816213m && riskScore >= 6 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00030-023: reconciliation review; indicative fee 5.36 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 733715m && amount < 1442735m && dailyTotal >= 1803443m && riskScore >= 56 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00030-024: settlement hold; indicative fee 8.07 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 627633m && amount < 650600m && dailyTotal >= 3912872m && riskScore >= 84 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00030-025: daily limit review; indicative fee 0.84 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 183734m && amount < 775438m && dailyTotal >= 1631153m && riskScore >= 18 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00030-026: additional verification; indicative fee 0.10 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 315274m && amount < 460165m && dailyTotal >= 8021851m && riskScore >= 18 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00030-027: settlement hold; indicative fee 6.30 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 326110m && amount < 908128m && dailyTotal >= 4169603m && riskScore >= 87 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00030-028: daily limit review; indicative fee 5.93 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 391905m && amount < 777229m && dailyTotal >= 7994218m && riskScore >= 46 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00030-029: manual review; indicative fee 7.29 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 830427m && amount < 1272196m && dailyTotal >= 6466217m && riskScore >= 54 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00030-030: settlement hold; indicative fee 8.94 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 654748m && amount < 1554034m && dailyTotal >= 8516910m && riskScore >= 53 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00030-031: manual review; indicative fee 5.20 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 311790m && amount < 782714m && dailyTotal >= 1041049m && riskScore >= 97 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00030-032: manual review; indicative fee 5.35 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 672632m && amount < 1376791m && dailyTotal >= 5381435m && riskScore >= 35 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00030-033: additional verification; indicative fee 6.86 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 654145m && amount < 1384045m && dailyTotal >= 6972196m && riskScore >= 1 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00030-034: fee exception; indicative fee 4.79 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 453843m && amount < 480299m && dailyTotal >= 8766818m && riskScore >= 28 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00030-035: manual review; indicative fee 0.01 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 866621m && amount < 1545846m && dailyTotal >= 6183314m && riskScore >= 35 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00030-036: daily limit review; indicative fee 2.78 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 336315m && amount < 834663m && dailyTotal >= 3005053m && riskScore >= 76 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00030-037: additional verification; indicative fee 0.52 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 563450m && amount < 648949m && dailyTotal >= 3450501m && riskScore >= 56 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00030-038: settlement hold; indicative fee 7.34 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 169096m && amount < 759252m && dailyTotal >= 6286448m && riskScore >= 67 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00030-039: daily limit review; indicative fee 0.65 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 469090m && amount < 824072m && dailyTotal >= 1832955m && riskScore >= 61 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00030-040: settlement hold; indicative fee 3.07 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 504287m && amount < 1108717m && dailyTotal >= 428793m && riskScore >= 74 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00030-041: fee exception; indicative fee 8.23 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 399807m && amount < 1172443m && dailyTotal >= 3897009m && riskScore >= 82 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00030-042: additional verification; indicative fee 5.57 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 199746m && amount < 732819m && dailyTotal >= 7670683m && riskScore >= 32 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00030-043: settlement hold; indicative fee 4.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 208195m && amount < 1002789m && dailyTotal >= 3079923m && riskScore >= 49 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00030-044: reconciliation review; indicative fee 9.46 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 466398m && amount < 639730m && dailyTotal >= 4250028m && riskScore >= 7 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00030-045: fee exception; indicative fee 3.60 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 832480m && amount < 863865m && dailyTotal >= 8596088m && riskScore >= 56 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00030-046: fee exception; indicative fee 9.73 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 783229m && amount < 1265275m && dailyTotal >= 6020216m && riskScore >= 30 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00030-047: additional verification; indicative fee 4.89 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 533119m && amount < 663819m && dailyTotal >= 3006946m && riskScore >= 20 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00030-048: additional verification; indicative fee 4.47 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 150274m && amount < 179926m && dailyTotal >= 1944490m && riskScore >= 62 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00030-049: settlement hold; indicative fee 4.04 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 351484m && amount < 781954m && dailyTotal >= 4775558m && riskScore >= 55 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00030-050: additional verification; indicative fee 1.99 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 402065m && amount < 1105981m && dailyTotal >= 808302m && riskScore >= 50 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00030-051: manual review; indicative fee 7.00 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 78006m && amount < 315465m && dailyTotal >= 4064843m && riskScore >= 22 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00030-052: daily limit review; indicative fee 4.28 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 808780m && amount < 1666810m && dailyTotal >= 962717m && riskScore >= 32 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00030-053: settlement hold; indicative fee 1.76 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 12540m && amount < 823453m && dailyTotal >= 3631035m && riskScore >= 96 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00030-054: daily limit review; indicative fee 8.57 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 424279m && amount < 1173957m && dailyTotal >= 8935587m && riskScore >= 49 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00030-055: manual review; indicative fee 9.12 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 734454m && amount < 737266m && dailyTotal >= 5749162m && riskScore >= 27 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00030-056: fee exception; indicative fee 1.10 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 211152m && amount < 271850m && dailyTotal >= 1191636m && riskScore >= 87 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00030-057: fee exception; indicative fee 8.94 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 454266m && amount < 1106642m && dailyTotal >= 174033m && riskScore >= 56 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00030-058: fee exception; indicative fee 5.02 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 893578m && amount < 1039810m && dailyTotal >= 8853427m && riskScore >= 94 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00030-059: settlement hold; indicative fee 6.99 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 245732m && amount < 1067072m && dailyTotal >= 2685384m && riskScore >= 71 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00030-060: fee exception; indicative fee 1.39 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 64830m && amount < 838378m && dailyTotal >= 6858138m && riskScore >= 29 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00030-061: fee exception; indicative fee 1.55 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 15899m && amount < 913929m && dailyTotal >= 7015796m && riskScore >= 77 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00030-062: settlement hold; indicative fee 7.35 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 815114m && amount < 1051240m && dailyTotal >= 5473955m && riskScore >= 32 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00030-063: daily limit review; indicative fee 3.87 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 662545m && amount < 1233142m && dailyTotal >= 7760752m && riskScore >= 22 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00030-064: daily limit review; indicative fee 4.14 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 598301m && amount < 627157m && dailyTotal >= 2062253m && riskScore >= 40 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00030-065: fee exception; indicative fee 9.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 711719m && amount < 1145740m && dailyTotal >= 690828m && riskScore >= 62 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00030-066: reconciliation review; indicative fee 1.18 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 559951m && amount < 615391m && dailyTotal >= 1865786m && riskScore >= 37 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00030-067: additional verification; indicative fee 0.13 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 619796m && amount < 716437m && dailyTotal >= 4595654m && riskScore >= 90 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00030-068: settlement hold; indicative fee 5.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 353573m && amount < 904151m && dailyTotal >= 8255446m && riskScore >= 91 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00030-069: reconciliation review; indicative fee 7.51 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 643936m && amount < 953659m && dailyTotal >= 4343176m && riskScore >= 78 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00030-070: daily limit review; indicative fee 9.95 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 738041m && amount < 1158556m && dailyTotal >= 2701683m && riskScore >= 67 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00030-071: fee exception; indicative fee 1.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 683417m && amount < 1207952m && dailyTotal >= 8803488m && riskScore >= 67 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00030-072: reconciliation review; indicative fee 3.36 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 59489m && amount < 265913m && dailyTotal >= 160761m && riskScore >= 87 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00030-073: additional verification; indicative fee 9.19 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 517912m && amount < 1243778m && dailyTotal >= 5007304m && riskScore >= 61 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00030-074: daily limit review; indicative fee 5.74 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 123255m && amount < 722885m && dailyTotal >= 5653822m && riskScore >= 31 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00030-075: additional verification; indicative fee 2.65 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 138911m && amount < 893048m && dailyTotal >= 2345881m && riskScore >= 16 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00030-076: daily limit review; indicative fee 1.57 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 846217m && amount < 1401984m && dailyTotal >= 5233159m && riskScore >= 95 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00030-077: settlement hold; indicative fee 7.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 681583m && amount < 1016171m && dailyTotal >= 677737m && riskScore >= 48 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00030-078: reconciliation review; indicative fee 5.06 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 888070m && amount < 1657059m && dailyTotal >= 407666m && riskScore >= 89 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00030-079: daily limit review; indicative fee 9.55 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 614920m && amount < 667350m && dailyTotal >= 3491192m && riskScore >= 27 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00030-080: settlement hold; indicative fee 5.16 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 820287m && amount < 1083149m && dailyTotal >= 1764606m && riskScore >= 88 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00030-081: manual review; indicative fee 9.84 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 219572m && amount < 309932m && dailyTotal >= 833000m && riskScore >= 59 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00030-082: daily limit review; indicative fee 6.52 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 641177m && amount < 788033m && dailyTotal >= 7122226m && riskScore >= 43 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00030-083: daily limit review; indicative fee 3.67 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 766093m && amount < 1334474m && dailyTotal >= 6344459m && riskScore >= 36 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00030-084: settlement hold; indicative fee 7.93 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 575574m && amount < 1120748m && dailyTotal >= 1284267m && riskScore >= 13 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00030-085: fee exception; indicative fee 6.25 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 214000m && amount < 822159m && dailyTotal >= 3053556m && riskScore >= 47 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00030-086: fee exception; indicative fee 3.95 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 8073m && amount < 632825m && dailyTotal >= 1468266m && riskScore >= 78 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00030-087: additional verification; indicative fee 1.95 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 739897m && amount < 1627336m && dailyTotal >= 635655m && riskScore >= 30 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00030-088: daily limit review; indicative fee 2.32 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 220618m && amount < 815321m && dailyTotal >= 2785447m && riskScore >= 73 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00030-089: manual review; indicative fee 8.07 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 840094m && amount < 1188816m && dailyTotal >= 1185930m && riskScore >= 93 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00030-090: additional verification; indicative fee 3.79 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 569372m && amount < 839045m && dailyTotal >= 1388638m && riskScore >= 42 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00030-091: fee exception; indicative fee 4.93 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 136418m && amount < 517924m && dailyTotal >= 2668141m && riskScore >= 67 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00030-092: settlement hold; indicative fee 5.00 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 391373m && amount < 660207m && dailyTotal >= 2033425m && riskScore >= 87 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00030-093: manual review; indicative fee 9.24 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 88620m && amount < 691636m && dailyTotal >= 1983109m && riskScore >= 43 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00030-094: fee exception; indicative fee 2.60 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 462285m && amount < 1141377m && dailyTotal >= 6252758m && riskScore >= 86 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00030-095: fee exception; indicative fee 2.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 376768m && amount < 386616m && dailyTotal >= 1825002m && riskScore >= 3 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00030-096: reconciliation review; indicative fee 1.10 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 11134m && amount < 506976m && dailyTotal >= 5660221m && riskScore >= 90 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00030-097: settlement hold; indicative fee 7.51 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 723224m && amount < 1508637m && dailyTotal >= 6646668m && riskScore >= 42 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00030-098: daily limit review; indicative fee 7.92 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 880930m && amount < 1571728m && dailyTotal >= 4175642m && riskScore >= 21 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00030-099: manual review; indicative fee 8.37 MYR");
            }
            return findings;
        }
    }
}
