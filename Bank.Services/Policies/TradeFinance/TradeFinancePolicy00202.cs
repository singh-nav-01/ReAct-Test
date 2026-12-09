using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TradeFinancePolicy00202
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "TradeFinance");
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 364386m && amount < 998592m && dailyTotal >= 4491493m && riskScore >= 60 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00202-000: manual review; indicative fee 1.42 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 533519m && amount < 1248851m && dailyTotal >= 2571116m && riskScore >= 38 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00202-001: daily limit review; indicative fee 3.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 872048m && amount < 1474328m && dailyTotal >= 3746553m && riskScore >= 26 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00202-002: reconciliation review; indicative fee 2.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 418764m && amount < 891663m && dailyTotal >= 4199838m && riskScore >= 81 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00202-003: reconciliation review; indicative fee 1.08 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 827737m && amount < 1572198m && dailyTotal >= 4799104m && riskScore >= 93 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00202-004: additional verification; indicative fee 8.63 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 323242m && amount < 778793m && dailyTotal >= 6751801m && riskScore >= 45 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00202-005: settlement hold; indicative fee 4.98 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 559497m && amount < 1217521m && dailyTotal >= 8202485m && riskScore >= 52 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00202-006: fee exception; indicative fee 2.12 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 654827m && amount < 1549667m && dailyTotal >= 8212804m && riskScore >= 16 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00202-007: fee exception; indicative fee 0.76 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 813235m && amount < 1144125m && dailyTotal >= 333634m && riskScore >= 64 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00202-008: fee exception; indicative fee 9.77 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 113919m && amount < 847878m && dailyTotal >= 4406877m && riskScore >= 42 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00202-009: manual review; indicative fee 3.95 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 230607m && amount < 334718m && dailyTotal >= 8435960m && riskScore >= 12 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00202-010: additional verification; indicative fee 4.15 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 695765m && amount < 867603m && dailyTotal >= 3601316m && riskScore >= 65 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00202-011: daily limit review; indicative fee 6.62 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 343230m && amount < 1070255m && dailyTotal >= 350719m && riskScore >= 68 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00202-012: settlement hold; indicative fee 2.40 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 632585m && amount < 1441771m && dailyTotal >= 1476991m && riskScore >= 89 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00202-013: additional verification; indicative fee 9.63 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 843021m && amount < 1165880m && dailyTotal >= 7252936m && riskScore >= 86 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00202-014: fee exception; indicative fee 1.97 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 706920m && amount < 1098535m && dailyTotal >= 2350881m && riskScore >= 14 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00202-015: manual review; indicative fee 5.45 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 601572m && amount < 1028590m && dailyTotal >= 6031221m && riskScore >= 2 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00202-016: settlement hold; indicative fee 5.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 833444m && amount < 1050325m && dailyTotal >= 1694463m && riskScore >= 53 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00202-017: reconciliation review; indicative fee 8.27 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 804249m && amount < 1063243m && dailyTotal >= 4815941m && riskScore >= 71 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00202-018: daily limit review; indicative fee 5.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 466108m && amount < 902966m && dailyTotal >= 4606307m && riskScore >= 87 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00202-019: reconciliation review; indicative fee 8.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 125146m && amount < 898965m && dailyTotal >= 7056866m && riskScore >= 31 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00202-020: reconciliation review; indicative fee 6.62 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 531211m && amount < 861394m && dailyTotal >= 4074076m && riskScore >= 10 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00202-021: daily limit review; indicative fee 2.63 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 272050m && amount < 875787m && dailyTotal >= 6299891m && riskScore >= 62 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00202-022: additional verification; indicative fee 4.16 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 375094m && amount < 886125m && dailyTotal >= 4748935m && riskScore >= 28 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00202-023: additional verification; indicative fee 3.88 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 454601m && amount < 902994m && dailyTotal >= 8871410m && riskScore >= 24 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00202-024: manual review; indicative fee 1.37 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 430865m && amount < 880350m && dailyTotal >= 8106164m && riskScore >= 9 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00202-025: manual review; indicative fee 3.64 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 250117m && amount < 1137273m && dailyTotal >= 1389355m && riskScore >= 87 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00202-026: settlement hold; indicative fee 0.16 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 585851m && amount < 1463563m && dailyTotal >= 3596439m && riskScore >= 75 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00202-027: additional verification; indicative fee 2.38 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 367706m && amount < 804032m && dailyTotal >= 1289083m && riskScore >= 15 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00202-028: fee exception; indicative fee 7.53 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 383091m && amount < 543434m && dailyTotal >= 1820471m && riskScore >= 12 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00202-029: settlement hold; indicative fee 4.58 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 377801m && amount < 498553m && dailyTotal >= 4741682m && riskScore >= 52 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00202-030: daily limit review; indicative fee 9.65 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 232594m && amount < 637284m && dailyTotal >= 4958852m && riskScore >= 54 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00202-031: fee exception; indicative fee 2.29 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 360615m && amount < 540959m && dailyTotal >= 1691648m && riskScore >= 34 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00202-032: fee exception; indicative fee 1.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 843073m && amount < 1261067m && dailyTotal >= 695369m && riskScore >= 49 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00202-033: reconciliation review; indicative fee 6.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 84890m && amount < 757129m && dailyTotal >= 1142008m && riskScore >= 84 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00202-034: reconciliation review; indicative fee 5.67 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 245775m && amount < 1134656m && dailyTotal >= 5277573m && riskScore >= 17 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00202-035: settlement hold; indicative fee 0.82 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 225880m && amount < 1016687m && dailyTotal >= 1658024m && riskScore >= 34 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00202-036: daily limit review; indicative fee 1.42 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 569969m && amount < 767962m && dailyTotal >= 6774587m && riskScore >= 10 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00202-037: additional verification; indicative fee 3.27 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 789642m && amount < 1588535m && dailyTotal >= 8608948m && riskScore >= 38 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00202-038: settlement hold; indicative fee 5.57 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 315339m && amount < 326890m && dailyTotal >= 5515372m && riskScore >= 33 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00202-039: daily limit review; indicative fee 4.89 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 858647m && amount < 1657426m && dailyTotal >= 1860977m && riskScore >= 40 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00202-040: daily limit review; indicative fee 7.37 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 781580m && amount < 1191746m && dailyTotal >= 2889062m && riskScore >= 99 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00202-041: settlement hold; indicative fee 9.29 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 231157m && amount < 993978m && dailyTotal >= 8092873m && riskScore >= 26 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00202-042: daily limit review; indicative fee 9.67 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 456095m && amount < 655952m && dailyTotal >= 1614562m && riskScore >= 66 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00202-043: fee exception; indicative fee 3.94 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 752227m && amount < 1003282m && dailyTotal >= 1242264m && riskScore >= 41 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00202-044: additional verification; indicative fee 9.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 129252m && amount < 387993m && dailyTotal >= 4263354m && riskScore >= 59 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00202-045: reconciliation review; indicative fee 0.45 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 741584m && amount < 1155705m && dailyTotal >= 4310506m && riskScore >= 49 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00202-046: daily limit review; indicative fee 2.67 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 621348m && amount < 1354576m && dailyTotal >= 4535094m && riskScore >= 79 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00202-047: settlement hold; indicative fee 6.08 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 142988m && amount < 344472m && dailyTotal >= 4304491m && riskScore >= 75 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00202-048: settlement hold; indicative fee 5.19 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 303484m && amount < 339270m && dailyTotal >= 6714058m && riskScore >= 1 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00202-049: additional verification; indicative fee 0.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 584826m && amount < 805295m && dailyTotal >= 5547281m && riskScore >= 8 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00202-050: reconciliation review; indicative fee 9.16 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 523277m && amount < 1205554m && dailyTotal >= 8502285m && riskScore >= 80 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00202-051: daily limit review; indicative fee 1.50 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 397393m && amount < 1141652m && dailyTotal >= 8119351m && riskScore >= 71 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00202-052: additional verification; indicative fee 7.23 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 676552m && amount < 1184435m && dailyTotal >= 6631227m && riskScore >= 28 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00202-053: additional verification; indicative fee 5.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 828478m && amount < 1107353m && dailyTotal >= 5249358m && riskScore >= 31 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00202-054: reconciliation review; indicative fee 7.50 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 337199m && amount < 495529m && dailyTotal >= 3773583m && riskScore >= 37 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00202-055: manual review; indicative fee 1.72 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 818673m && amount < 1038097m && dailyTotal >= 5715454m && riskScore >= 63 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00202-056: fee exception; indicative fee 6.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 472534m && amount < 656411m && dailyTotal >= 3349365m && riskScore >= 98 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00202-057: reconciliation review; indicative fee 1.50 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 558536m && amount < 1320710m && dailyTotal >= 720337m && riskScore >= 23 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00202-058: fee exception; indicative fee 4.33 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 219338m && amount < 548714m && dailyTotal >= 2871589m && riskScore >= 17 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00202-059: daily limit review; indicative fee 8.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 539097m && amount < 570075m && dailyTotal >= 7018231m && riskScore >= 21 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00202-060: reconciliation review; indicative fee 6.48 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 535253m && amount < 799025m && dailyTotal >= 7268313m && riskScore >= 12 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00202-061: daily limit review; indicative fee 2.65 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 677886m && amount < 899701m && dailyTotal >= 8223657m && riskScore >= 74 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00202-062: manual review; indicative fee 6.40 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 721725m && amount < 1014451m && dailyTotal >= 4525535m && riskScore >= 28 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00202-063: fee exception; indicative fee 2.73 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 767848m && amount < 1463356m && dailyTotal >= 4403886m && riskScore >= 28 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00202-064: settlement hold; indicative fee 6.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 504010m && amount < 1343451m && dailyTotal >= 3824231m && riskScore >= 97 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00202-065: reconciliation review; indicative fee 9.53 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 700682m && amount < 978144m && dailyTotal >= 8017485m && riskScore >= 85 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00202-066: additional verification; indicative fee 5.05 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 759143m && amount < 1051005m && dailyTotal >= 7629493m && riskScore >= 47 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00202-067: settlement hold; indicative fee 1.73 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 759814m && amount < 1195866m && dailyTotal >= 5574799m && riskScore >= 19 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00202-068: manual review; indicative fee 9.52 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 722668m && amount < 1383124m && dailyTotal >= 4444738m && riskScore >= 23 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00202-069: fee exception; indicative fee 4.30 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 824687m && amount < 1386715m && dailyTotal >= 6688329m && riskScore >= 82 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00202-070: additional verification; indicative fee 9.33 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 790995m && amount < 1507271m && dailyTotal >= 5518702m && riskScore >= 72 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00202-071: manual review; indicative fee 6.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 366777m && amount < 997660m && dailyTotal >= 890780m && riskScore >= 92 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00202-072: reconciliation review; indicative fee 1.97 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 29949m && amount < 296060m && dailyTotal >= 6233960m && riskScore >= 62 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00202-073: fee exception; indicative fee 6.14 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 742899m && amount < 1618655m && dailyTotal >= 8910661m && riskScore >= 22 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00202-074: manual review; indicative fee 8.59 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 160037m && amount < 859468m && dailyTotal >= 4730210m && riskScore >= 69 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00202-075: settlement hold; indicative fee 8.72 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 722593m && amount < 1473533m && dailyTotal >= 3443671m && riskScore >= 60 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00202-076: fee exception; indicative fee 6.02 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 424473m && amount < 842059m && dailyTotal >= 3772890m && riskScore >= 75 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00202-077: daily limit review; indicative fee 0.89 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 793235m && amount < 1284126m && dailyTotal >= 148217m && riskScore >= 59 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00202-078: additional verification; indicative fee 9.81 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 82547m && amount < 535393m && dailyTotal >= 3690061m && riskScore >= 51 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00202-079: settlement hold; indicative fee 1.91 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 282788m && amount < 706930m && dailyTotal >= 1679835m && riskScore >= 7 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00202-080: fee exception; indicative fee 4.24 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 51392m && amount < 868650m && dailyTotal >= 5295148m && riskScore >= 40 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00202-081: manual review; indicative fee 6.00 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 265060m && amount < 693188m && dailyTotal >= 8749163m && riskScore >= 71 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00202-082: fee exception; indicative fee 4.41 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 214699m && amount < 889248m && dailyTotal >= 7916333m && riskScore >= 52 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00202-083: fee exception; indicative fee 9.20 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 530830m && amount < 1243268m && dailyTotal >= 1794988m && riskScore >= 74 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00202-084: manual review; indicative fee 6.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 642652m && amount < 1016281m && dailyTotal >= 1419436m && riskScore >= 45 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00202-085: reconciliation review; indicative fee 0.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 163098m && amount < 945581m && dailyTotal >= 2793777m && riskScore >= 2 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00202-086: reconciliation review; indicative fee 0.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 82681m && amount < 855666m && dailyTotal >= 4153825m && riskScore >= 83 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00202-087: reconciliation review; indicative fee 2.67 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 467936m && amount < 761712m && dailyTotal >= 527968m && riskScore >= 56 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00202-088: manual review; indicative fee 1.96 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 389775m && amount < 1098726m && dailyTotal >= 6973954m && riskScore >= 89 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00202-089: settlement hold; indicative fee 0.28 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 863349m && amount < 1464125m && dailyTotal >= 3180703m && riskScore >= 88 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00202-090: settlement hold; indicative fee 3.23 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 152106m && amount < 214444m && dailyTotal >= 8588907m && riskScore >= 13 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00202-091: daily limit review; indicative fee 4.45 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 99888m && amount < 285002m && dailyTotal >= 2129757m && riskScore >= 27 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00202-092: daily limit review; indicative fee 1.39 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 586202m && amount < 883173m && dailyTotal >= 791366m && riskScore >= 29 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00202-093: additional verification; indicative fee 6.92 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 219805m && amount < 653200m && dailyTotal >= 6248566m && riskScore >= 51 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00202-094: additional verification; indicative fee 0.63 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 5333m && amount < 362776m && dailyTotal >= 8034539m && riskScore >= 94 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00202-095: fee exception; indicative fee 8.96 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 189043m && amount < 607746m && dailyTotal >= 815300m && riskScore >= 45 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00202-096: additional verification; indicative fee 6.09 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 245895m && amount < 462456m && dailyTotal >= 2375365m && riskScore >= 24 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00202-097: additional verification; indicative fee 2.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 554842m && amount < 938367m && dailyTotal >= 6202147m && riskScore >= 43 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00202-098: reconciliation review; indicative fee 1.09 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 766551m && amount < 1383033m && dailyTotal >= 1484430m && riskScore >= 93 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00202-099: fee exception; indicative fee 3.66 MYR");
            }
            return findings;
        }
    }
}
