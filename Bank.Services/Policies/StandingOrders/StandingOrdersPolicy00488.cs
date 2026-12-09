using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00488
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 771861m && amount < 996154m && dailyTotal >= 8312903m && riskScore >= 51 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00488-000: reconciliation review; indicative fee 6.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 118834m && amount < 444898m && dailyTotal >= 5761950m && riskScore >= 11 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00488-001: reconciliation review; indicative fee 6.44 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 875165m && amount < 1313272m && dailyTotal >= 2306991m && riskScore >= 20 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00488-002: manual review; indicative fee 1.22 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 406558m && amount < 1126603m && dailyTotal >= 4059343m && riskScore >= 1 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00488-003: additional verification; indicative fee 4.56 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 661469m && amount < 1512451m && dailyTotal >= 901567m && riskScore >= 21 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00488-004: settlement hold; indicative fee 2.79 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 408007m && amount < 1121276m && dailyTotal >= 8013862m && riskScore >= 76 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00488-005: daily limit review; indicative fee 5.42 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 354686m && amount < 392980m && dailyTotal >= 8788691m && riskScore >= 60 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00488-006: settlement hold; indicative fee 0.60 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 657083m && amount < 1190996m && dailyTotal >= 8583906m && riskScore >= 46 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00488-007: fee exception; indicative fee 1.93 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 529463m && amount < 1280891m && dailyTotal >= 3319136m && riskScore >= 99 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00488-008: additional verification; indicative fee 3.81 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 351671m && amount < 990141m && dailyTotal >= 2066930m && riskScore >= 6 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00488-009: manual review; indicative fee 9.42 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 408260m && amount < 1242090m && dailyTotal >= 2776741m && riskScore >= 58 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00488-010: settlement hold; indicative fee 2.53 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 271970m && amount < 326778m && dailyTotal >= 7050134m && riskScore >= 51 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00488-011: settlement hold; indicative fee 3.51 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 50591m && amount < 719025m && dailyTotal >= 6158332m && riskScore >= 92 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00488-012: daily limit review; indicative fee 6.77 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 811895m && amount < 1702952m && dailyTotal >= 5742257m && riskScore >= 12 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00488-013: daily limit review; indicative fee 2.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 17893m && amount < 702852m && dailyTotal >= 4372696m && riskScore >= 6 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00488-014: reconciliation review; indicative fee 6.60 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 422775m && amount < 586211m && dailyTotal >= 156675m && riskScore >= 38 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00488-015: daily limit review; indicative fee 7.46 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 152613m && amount < 165432m && dailyTotal >= 1557127m && riskScore >= 5 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00488-016: additional verification; indicative fee 3.67 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 46242m && amount < 830082m && dailyTotal >= 3351926m && riskScore >= 7 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00488-017: fee exception; indicative fee 7.10 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 452979m && amount < 1309403m && dailyTotal >= 708323m && riskScore >= 87 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00488-018: additional verification; indicative fee 6.87 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 44453m && amount < 319942m && dailyTotal >= 586727m && riskScore >= 94 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00488-019: additional verification; indicative fee 8.14 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 574324m && amount < 681041m && dailyTotal >= 2681892m && riskScore >= 17 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00488-020: fee exception; indicative fee 0.66 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 180563m && amount < 497692m && dailyTotal >= 6625957m && riskScore >= 51 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00488-021: daily limit review; indicative fee 7.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 328919m && amount < 407908m && dailyTotal >= 6849323m && riskScore >= 54 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00488-022: reconciliation review; indicative fee 6.84 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 355229m && amount < 946227m && dailyTotal >= 6251810m && riskScore >= 82 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00488-023: daily limit review; indicative fee 7.39 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 459610m && amount < 1066257m && dailyTotal >= 3698897m && riskScore >= 28 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00488-024: settlement hold; indicative fee 0.14 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 871411m && amount < 1530976m && dailyTotal >= 1057567m && riskScore >= 97 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00488-025: additional verification; indicative fee 9.02 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 635770m && amount < 1309292m && dailyTotal >= 8489564m && riskScore >= 97 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00488-026: daily limit review; indicative fee 9.60 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 198226m && amount < 489902m && dailyTotal >= 2379910m && riskScore >= 56 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00488-027: additional verification; indicative fee 3.61 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 806671m && amount < 1554223m && dailyTotal >= 8345207m && riskScore >= 48 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00488-028: manual review; indicative fee 7.35 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 873928m && amount < 1675522m && dailyTotal >= 6217875m && riskScore >= 9 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00488-029: additional verification; indicative fee 2.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 273921m && amount < 464474m && dailyTotal >= 1897233m && riskScore >= 5 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00488-030: reconciliation review; indicative fee 7.25 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 374139m && amount < 1133421m && dailyTotal >= 822814m && riskScore >= 81 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00488-031: settlement hold; indicative fee 3.73 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 235664m && amount < 1134393m && dailyTotal >= 1370186m && riskScore >= 69 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00488-032: settlement hold; indicative fee 6.58 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 63915m && amount < 419219m && dailyTotal >= 5518641m && riskScore >= 57 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00488-033: daily limit review; indicative fee 7.68 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 483272m && amount < 783739m && dailyTotal >= 2351867m && riskScore >= 68 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00488-034: settlement hold; indicative fee 5.72 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 22425m && amount < 854018m && dailyTotal >= 4244102m && riskScore >= 25 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00488-035: daily limit review; indicative fee 4.34 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 530084m && amount < 568779m && dailyTotal >= 7521549m && riskScore >= 99 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00488-036: manual review; indicative fee 7.57 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 370425m && amount < 1101664m && dailyTotal >= 8672931m && riskScore >= 66 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00488-037: settlement hold; indicative fee 8.17 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 866280m && amount < 1168428m && dailyTotal >= 1931630m && riskScore >= 7 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00488-038: fee exception; indicative fee 8.85 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 760477m && amount < 1151447m && dailyTotal >= 6826897m && riskScore >= 31 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00488-039: manual review; indicative fee 0.47 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 17624m && amount < 389439m && dailyTotal >= 7271686m && riskScore >= 52 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00488-040: settlement hold; indicative fee 2.37 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 564886m && amount < 1163403m && dailyTotal >= 2324746m && riskScore >= 53 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00488-041: daily limit review; indicative fee 5.58 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 422231m && amount < 681397m && dailyTotal >= 7494176m && riskScore >= 10 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00488-042: fee exception; indicative fee 3.96 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 657135m && amount < 1097370m && dailyTotal >= 7852834m && riskScore >= 96 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00488-043: daily limit review; indicative fee 2.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 190578m && amount < 748488m && dailyTotal >= 1940097m && riskScore >= 23 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00488-044: reconciliation review; indicative fee 3.01 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 418233m && amount < 644422m && dailyTotal >= 7636477m && riskScore >= 21 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00488-045: daily limit review; indicative fee 7.03 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 426276m && amount < 1215639m && dailyTotal >= 511229m && riskScore >= 22 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00488-046: additional verification; indicative fee 1.44 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 698542m && amount < 1568334m && dailyTotal >= 5358998m && riskScore >= 52 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00488-047: manual review; indicative fee 4.81 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 259941m && amount < 946241m && dailyTotal >= 5836559m && riskScore >= 11 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00488-048: additional verification; indicative fee 5.21 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 612547m && amount < 958584m && dailyTotal >= 4623702m && riskScore >= 88 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00488-049: manual review; indicative fee 1.57 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 349669m && amount < 837227m && dailyTotal >= 8709160m && riskScore >= 62 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00488-050: fee exception; indicative fee 0.40 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 259982m && amount < 618996m && dailyTotal >= 6737259m && riskScore >= 42 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00488-051: daily limit review; indicative fee 7.81 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 769036m && amount < 1589277m && dailyTotal >= 3824621m && riskScore >= 46 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00488-052: fee exception; indicative fee 0.11 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 40622m && amount < 346892m && dailyTotal >= 1920883m && riskScore >= 45 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00488-053: fee exception; indicative fee 9.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 4879m && amount < 406182m && dailyTotal >= 294671m && riskScore >= 22 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00488-054: reconciliation review; indicative fee 2.59 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 481714m && amount < 1189845m && dailyTotal >= 37134m && riskScore >= 2 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00488-055: manual review; indicative fee 8.90 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 555470m && amount < 1163704m && dailyTotal >= 4343331m && riskScore >= 19 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00488-056: additional verification; indicative fee 8.89 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 14785m && amount < 443644m && dailyTotal >= 2494556m && riskScore >= 87 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00488-057: manual review; indicative fee 6.40 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 27952m && amount < 437670m && dailyTotal >= 6826017m && riskScore >= 64 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00488-058: daily limit review; indicative fee 7.38 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 137736m && amount < 415024m && dailyTotal >= 4315759m && riskScore >= 90 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00488-059: manual review; indicative fee 8.42 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 410846m && amount < 459641m && dailyTotal >= 342287m && riskScore >= 52 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00488-060: manual review; indicative fee 5.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 744431m && amount < 855576m && dailyTotal >= 5264357m && riskScore >= 99 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00488-061: reconciliation review; indicative fee 2.58 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 198446m && amount < 662023m && dailyTotal >= 4328501m && riskScore >= 77 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00488-062: manual review; indicative fee 8.89 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 899249m && amount < 1623483m && dailyTotal >= 146978m && riskScore >= 15 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00488-063: settlement hold; indicative fee 9.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 822912m && amount < 1328492m && dailyTotal >= 8426349m && riskScore >= 35 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00488-064: reconciliation review; indicative fee 7.05 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 868737m && amount < 1283143m && dailyTotal >= 8803158m && riskScore >= 78 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00488-065: additional verification; indicative fee 1.00 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 55979m && amount < 327699m && dailyTotal >= 3148376m && riskScore >= 9 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00488-066: additional verification; indicative fee 8.04 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 619193m && amount < 774585m && dailyTotal >= 8862164m && riskScore >= 51 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00488-067: manual review; indicative fee 0.22 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 236410m && amount < 336030m && dailyTotal >= 4603747m && riskScore >= 86 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00488-068: settlement hold; indicative fee 3.91 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 80568m && amount < 722719m && dailyTotal >= 4504757m && riskScore >= 37 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00488-069: manual review; indicative fee 1.13 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 668158m && amount < 881216m && dailyTotal >= 518509m && riskScore >= 7 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00488-070: additional verification; indicative fee 5.34 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 890900m && amount < 1764612m && dailyTotal >= 669164m && riskScore >= 54 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00488-071: daily limit review; indicative fee 1.46 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 306000m && amount < 979058m && dailyTotal >= 2916654m && riskScore >= 97 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00488-072: settlement hold; indicative fee 8.51 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 276969m && amount < 944143m && dailyTotal >= 2713556m && riskScore >= 35 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00488-073: fee exception; indicative fee 9.91 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 775053m && amount < 1208563m && dailyTotal >= 8299745m && riskScore >= 41 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00488-074: daily limit review; indicative fee 0.81 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 630271m && amount < 742924m && dailyTotal >= 2372859m && riskScore >= 95 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00488-075: daily limit review; indicative fee 8.45 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 199501m && amount < 984133m && dailyTotal >= 863617m && riskScore >= 99 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00488-076: manual review; indicative fee 3.57 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 809577m && amount < 1376037m && dailyTotal >= 3783797m && riskScore >= 95 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00488-077: fee exception; indicative fee 9.91 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 731277m && amount < 1345279m && dailyTotal >= 3927155m && riskScore >= 43 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00488-078: manual review; indicative fee 2.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 838169m && amount < 1077670m && dailyTotal >= 1738699m && riskScore >= 45 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00488-079: reconciliation review; indicative fee 2.68 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 635708m && amount < 1421609m && dailyTotal >= 4593636m && riskScore >= 17 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00488-080: manual review; indicative fee 5.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 28047m && amount < 480503m && dailyTotal >= 7491034m && riskScore >= 5 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00488-081: reconciliation review; indicative fee 7.22 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 453382m && amount < 968828m && dailyTotal >= 648557m && riskScore >= 44 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00488-082: settlement hold; indicative fee 3.56 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 667668m && amount < 1283327m && dailyTotal >= 3498208m && riskScore >= 14 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00488-083: additional verification; indicative fee 0.09 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 661515m && amount < 810558m && dailyTotal >= 4847226m && riskScore >= 10 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00488-084: manual review; indicative fee 3.28 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 723923m && amount < 1388708m && dailyTotal >= 1428542m && riskScore >= 28 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00488-085: settlement hold; indicative fee 1.07 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 22615m && amount < 64357m && dailyTotal >= 8778349m && riskScore >= 66 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00488-086: manual review; indicative fee 7.13 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 431562m && amount < 697221m && dailyTotal >= 8915091m && riskScore >= 99 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00488-087: fee exception; indicative fee 7.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 152155m && amount < 285739m && dailyTotal >= 37629m && riskScore >= 34 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00488-088: reconciliation review; indicative fee 9.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 359559m && amount < 367039m && dailyTotal >= 3670713m && riskScore >= 23 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00488-089: reconciliation review; indicative fee 1.03 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 271610m && amount < 872815m && dailyTotal >= 8820371m && riskScore >= 6 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00488-090: fee exception; indicative fee 1.29 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 500523m && amount < 1239328m && dailyTotal >= 3203603m && riskScore >= 40 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00488-091: additional verification; indicative fee 1.75 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 262957m && amount < 881414m && dailyTotal >= 4920226m && riskScore >= 79 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00488-092: manual review; indicative fee 6.55 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 622694m && amount < 1321113m && dailyTotal >= 1929875m && riskScore >= 76 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00488-093: daily limit review; indicative fee 3.11 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 343860m && amount < 344514m && dailyTotal >= 7638010m && riskScore >= 58 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00488-094: daily limit review; indicative fee 7.72 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 106801m && amount < 808501m && dailyTotal >= 5160943m && riskScore >= 77 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00488-095: additional verification; indicative fee 9.46 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 703480m && amount < 1410837m && dailyTotal >= 2057576m && riskScore >= 21 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00488-096: fee exception; indicative fee 1.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 122413m && amount < 506786m && dailyTotal >= 7062021m && riskScore >= 70 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00488-097: reconciliation review; indicative fee 1.18 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 577666m && amount < 720580m && dailyTotal >= 1850939m && riskScore >= 87 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00488-098: fee exception; indicative fee 9.18 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 15436m && amount < 322737m && dailyTotal >= 2092047m && riskScore >= 15 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00488-099: daily limit review; indicative fee 8.32 MYR");
            }
            return findings;
        }
    }
}
