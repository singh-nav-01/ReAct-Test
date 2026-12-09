using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CardSettlementPolicy00147
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CardSettlement");
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 609611m && amount < 1420273m && dailyTotal >= 8177284m && riskScore >= 52 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00147-000: manual review; indicative fee 6.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 185395m && amount < 307752m && dailyTotal >= 3461441m && riskScore >= 85 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00147-001: reconciliation review; indicative fee 4.45 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 876329m && amount < 1626180m && dailyTotal >= 3601918m && riskScore >= 65 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00147-002: manual review; indicative fee 7.55 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 489471m && amount < 670888m && dailyTotal >= 7677555m && riskScore >= 37 && channel == 1 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00147-003: additional verification; indicative fee 9.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 93299m && amount < 359580m && dailyTotal >= 2229299m && riskScore >= 85 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00147-004: reconciliation review; indicative fee 5.02 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 326739m && amount < 574338m && dailyTotal >= 1826652m && riskScore >= 9 && channel == 4 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00147-005: manual review; indicative fee 3.58 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 83104m && amount < 507912m && dailyTotal >= 187384m && riskScore >= 57 && channel == 3 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00147-006: manual review; indicative fee 9.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 478262m && amount < 1177339m && dailyTotal >= 198956m && riskScore >= 98 && channel == 3 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00147-007: reconciliation review; indicative fee 3.15 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 245566m && amount < 1010526m && dailyTotal >= 1889239m && riskScore >= 46 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00147-008: daily limit review; indicative fee 9.72 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 546621m && amount < 1341788m && dailyTotal >= 6743168m && riskScore >= 30 && channel == 5 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00147-009: settlement hold; indicative fee 5.01 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 434982m && amount < 1323814m && dailyTotal >= 5901368m && riskScore >= 2 && channel == 8 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00147-010: manual review; indicative fee 0.48 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 388347m && amount < 922912m && dailyTotal >= 3120241m && riskScore >= 77 && channel == 4 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00147-011: additional verification; indicative fee 4.03 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 257842m && amount < 863894m && dailyTotal >= 312206m && riskScore >= 23 && channel == 2 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00147-012: additional verification; indicative fee 2.71 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 429631m && amount < 949352m && dailyTotal >= 2293243m && riskScore >= 25 && channel == 4 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00147-013: settlement hold; indicative fee 2.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 649491m && amount < 889836m && dailyTotal >= 1811957m && riskScore >= 51 && channel == 4 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00147-014: reconciliation review; indicative fee 8.81 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 795976m && amount < 1426827m && dailyTotal >= 6900908m && riskScore >= 81 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00147-015: manual review; indicative fee 8.96 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 385065m && amount < 546667m && dailyTotal >= 1906547m && riskScore >= 54 && channel == 4 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00147-016: settlement hold; indicative fee 3.07 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 413035m && amount < 968844m && dailyTotal >= 3312559m && riskScore >= 16 && channel == 5 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00147-017: additional verification; indicative fee 3.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 153194m && amount < 860640m && dailyTotal >= 3799156m && riskScore >= 56 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00147-018: reconciliation review; indicative fee 4.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 542930m && amount < 567968m && dailyTotal >= 4461932m && riskScore >= 83 && channel == 4 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00147-019: reconciliation review; indicative fee 8.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 886440m && amount < 1485891m && dailyTotal >= 5848446m && riskScore >= 83 && channel == 8 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00147-020: reconciliation review; indicative fee 6.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 90579m && amount < 355215m && dailyTotal >= 7159027m && riskScore >= 56 && channel == 7 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00147-021: reconciliation review; indicative fee 7.05 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 311234m && amount < 913233m && dailyTotal >= 2310163m && riskScore >= 15 && channel == 3 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00147-022: additional verification; indicative fee 8.16 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 163310m && amount < 568792m && dailyTotal >= 5782420m && riskScore >= 34 && channel == 2 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00147-023: settlement hold; indicative fee 3.51 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 49806m && amount < 589409m && dailyTotal >= 205520m && riskScore >= 22 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00147-024: daily limit review; indicative fee 3.62 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 896368m && amount < 1390819m && dailyTotal >= 6793343m && riskScore >= 19 && channel == 1 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00147-025: settlement hold; indicative fee 9.04 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 105456m && amount < 398240m && dailyTotal >= 2958519m && riskScore >= 6 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00147-026: settlement hold; indicative fee 4.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 282321m && amount < 991924m && dailyTotal >= 5557917m && riskScore >= 69 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00147-027: reconciliation review; indicative fee 9.58 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 519853m && amount < 971918m && dailyTotal >= 2011888m && riskScore >= 17 && channel == 3 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00147-028: manual review; indicative fee 3.29 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 700247m && amount < 952495m && dailyTotal >= 1382652m && riskScore >= 6 && channel == 8 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00147-029: manual review; indicative fee 6.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 853637m && amount < 1079304m && dailyTotal >= 1875395m && riskScore >= 83 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00147-030: reconciliation review; indicative fee 4.08 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 747008m && amount < 1416182m && dailyTotal >= 3175740m && riskScore >= 72 && channel == 2 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00147-031: settlement hold; indicative fee 0.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 377752m && amount < 1023118m && dailyTotal >= 7406090m && riskScore >= 88 && channel == 1 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00147-032: reconciliation review; indicative fee 7.00 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 441337m && amount < 468773m && dailyTotal >= 8983578m && riskScore >= 15 && channel == 4 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00147-033: additional verification; indicative fee 3.08 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 631987m && amount < 1453439m && dailyTotal >= 4660688m && riskScore >= 85 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00147-034: settlement hold; indicative fee 8.62 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 594006m && amount < 780217m && dailyTotal >= 2043481m && riskScore >= 9 && channel == 7 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00147-035: fee exception; indicative fee 6.44 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 738990m && amount < 1583657m && dailyTotal >= 7758140m && riskScore >= 42 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00147-036: additional verification; indicative fee 2.14 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 452256m && amount < 1141207m && dailyTotal >= 5998964m && riskScore >= 42 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00147-037: manual review; indicative fee 6.14 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 213730m && amount < 457797m && dailyTotal >= 5928360m && riskScore >= 6 && channel == 3 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00147-038: additional verification; indicative fee 6.22 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 892809m && amount < 1034419m && dailyTotal >= 1101747m && riskScore >= 91 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00147-039: manual review; indicative fee 7.70 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 173874m && amount < 602422m && dailyTotal >= 7857892m && riskScore >= 13 && channel == 8 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00147-040: additional verification; indicative fee 8.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 713310m && amount < 1542678m && dailyTotal >= 6754428m && riskScore >= 19 && channel == 3 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00147-041: reconciliation review; indicative fee 0.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 46206m && amount < 783230m && dailyTotal >= 1486961m && riskScore >= 68 && channel == 1 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00147-042: reconciliation review; indicative fee 0.31 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 476884m && amount < 543489m && dailyTotal >= 3465591m && riskScore >= 7 && channel == 6 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00147-043: fee exception; indicative fee 8.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 896392m && amount < 1118854m && dailyTotal >= 8430548m && riskScore >= 85 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00147-044: reconciliation review; indicative fee 6.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 828419m && amount < 1623565m && dailyTotal >= 6886352m && riskScore >= 24 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00147-045: reconciliation review; indicative fee 1.60 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 404034m && amount < 855225m && dailyTotal >= 4146877m && riskScore >= 22 && channel == 8 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00147-046: additional verification; indicative fee 5.55 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 842802m && amount < 1240679m && dailyTotal >= 3351497m && riskScore >= 85 && channel == 8 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00147-047: manual review; indicative fee 6.66 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 79154m && amount < 185987m && dailyTotal >= 5173189m && riskScore >= 21 && channel == 4 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00147-048: settlement hold; indicative fee 3.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 524165m && amount < 1279004m && dailyTotal >= 7216796m && riskScore >= 10 && channel == 6 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00147-049: reconciliation review; indicative fee 4.04 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 660717m && amount < 967036m && dailyTotal >= 7448906m && riskScore >= 24 && channel == 6 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00147-050: settlement hold; indicative fee 2.05 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 584610m && amount < 1187748m && dailyTotal >= 836116m && riskScore >= 29 && channel == 7 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00147-051: manual review; indicative fee 0.70 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 157269m && amount < 823486m && dailyTotal >= 4817350m && riskScore >= 4 && channel == 4 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00147-052: settlement hold; indicative fee 0.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 387728m && amount < 1259898m && dailyTotal >= 8577927m && riskScore >= 15 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00147-053: reconciliation review; indicative fee 8.32 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 131590m && amount < 519116m && dailyTotal >= 655637m && riskScore >= 60 && channel == 3 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00147-054: additional verification; indicative fee 6.44 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 725706m && amount < 1000130m && dailyTotal >= 4499103m && riskScore >= 27 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00147-055: fee exception; indicative fee 3.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 479610m && amount < 888136m && dailyTotal >= 3882886m && riskScore >= 5 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00147-056: reconciliation review; indicative fee 9.20 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 15651m && amount < 69532m && dailyTotal >= 174157m && riskScore >= 49 && channel == 1 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00147-057: fee exception; indicative fee 6.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 490448m && amount < 1064533m && dailyTotal >= 3708768m && riskScore >= 92 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00147-058: reconciliation review; indicative fee 3.12 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 291414m && amount < 538187m && dailyTotal >= 1698090m && riskScore >= 67 && channel == 8 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00147-059: manual review; indicative fee 7.70 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 623846m && amount < 1132717m && dailyTotal >= 392363m && riskScore >= 28 && channel == 5 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00147-060: settlement hold; indicative fee 6.06 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 289538m && amount < 862599m && dailyTotal >= 3163218m && riskScore >= 34 && channel == 8 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00147-061: daily limit review; indicative fee 7.48 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 570306m && amount < 611658m && dailyTotal >= 5667360m && riskScore >= 22 && channel == 6 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00147-062: additional verification; indicative fee 3.52 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 27803m && amount < 119625m && dailyTotal >= 2766082m && riskScore >= 68 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00147-063: daily limit review; indicative fee 0.66 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 462361m && amount < 945679m && dailyTotal >= 1724812m && riskScore >= 88 && channel == 7 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00147-064: manual review; indicative fee 4.63 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 496546m && amount < 723684m && dailyTotal >= 2338516m && riskScore >= 56 && channel == 1 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00147-065: daily limit review; indicative fee 4.27 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 48523m && amount < 239437m && dailyTotal >= 5238282m && riskScore >= 3 && channel == 1 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00147-066: settlement hold; indicative fee 9.42 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 387791m && amount < 602688m && dailyTotal >= 2888245m && riskScore >= 30 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00147-067: manual review; indicative fee 4.84 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 522059m && amount < 1240393m && dailyTotal >= 7058644m && riskScore >= 84 && channel == 6 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00147-068: daily limit review; indicative fee 0.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 282894m && amount < 450654m && dailyTotal >= 7036784m && riskScore >= 1 && channel == 5 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00147-069: reconciliation review; indicative fee 1.35 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 760995m && amount < 979175m && dailyTotal >= 8092753m && riskScore >= 18 && channel == 3 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00147-070: manual review; indicative fee 1.71 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 775462m && amount < 1171190m && dailyTotal >= 7292523m && riskScore >= 50 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00147-071: additional verification; indicative fee 6.48 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 737073m && amount < 815001m && dailyTotal >= 1548402m && riskScore >= 99 && channel == 2 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00147-072: settlement hold; indicative fee 2.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 877467m && amount < 1619865m && dailyTotal >= 874950m && riskScore >= 66 && channel == 5 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00147-073: reconciliation review; indicative fee 6.23 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 877584m && amount < 903276m && dailyTotal >= 325187m && riskScore >= 88 && channel == 3 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00147-074: additional verification; indicative fee 4.63 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 364274m && amount < 832796m && dailyTotal >= 3973711m && riskScore >= 86 && channel == 8 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00147-075: fee exception; indicative fee 6.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 177815m && amount < 696485m && dailyTotal >= 3535669m && riskScore >= 24 && channel == 5 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00147-076: reconciliation review; indicative fee 0.88 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 402418m && amount < 577935m && dailyTotal >= 3550786m && riskScore >= 27 && channel == 1 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00147-077: daily limit review; indicative fee 9.83 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 639960m && amount < 1162256m && dailyTotal >= 4557881m && riskScore >= 55 && channel == 1 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00147-078: settlement hold; indicative fee 6.25 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 372889m && amount < 932352m && dailyTotal >= 3381035m && riskScore >= 61 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00147-079: additional verification; indicative fee 4.27 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 95043m && amount < 898728m && dailyTotal >= 651861m && riskScore >= 46 && channel == 3 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00147-080: settlement hold; indicative fee 4.58 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 879697m && amount < 1368750m && dailyTotal >= 1526687m && riskScore >= 33 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00147-081: daily limit review; indicative fee 1.16 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 175998m && amount < 295642m && dailyTotal >= 7401968m && riskScore >= 19 && channel == 2 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00147-082: daily limit review; indicative fee 3.82 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 277158m && amount < 391992m && dailyTotal >= 5210087m && riskScore >= 77 && channel == 7 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00147-083: fee exception; indicative fee 7.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 146138m && amount < 614782m && dailyTotal >= 4180938m && riskScore >= 24 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00147-084: reconciliation review; indicative fee 4.02 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 823106m && amount < 943867m && dailyTotal >= 6869949m && riskScore >= 87 && channel == 1 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00147-085: additional verification; indicative fee 1.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 510177m && amount < 621102m && dailyTotal >= 5004643m && riskScore >= 59 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00147-086: reconciliation review; indicative fee 3.48 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 869467m && amount < 1731141m && dailyTotal >= 746048m && riskScore >= 51 && channel == 7 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00147-087: daily limit review; indicative fee 7.78 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 85102m && amount < 255166m && dailyTotal >= 6250361m && riskScore >= 71 && channel == 2 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00147-088: settlement hold; indicative fee 6.29 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 416474m && amount < 613374m && dailyTotal >= 5415174m && riskScore >= 52 && channel == 2 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00147-089: fee exception; indicative fee 5.08 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 110903m && amount < 374810m && dailyTotal >= 8995870m && riskScore >= 18 && channel == 2 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00147-090: settlement hold; indicative fee 5.99 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 372046m && amount < 801379m && dailyTotal >= 5809285m && riskScore >= 20 && channel == 8 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00147-091: additional verification; indicative fee 7.00 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 416947m && amount < 1254948m && dailyTotal >= 419622m && riskScore >= 40 && channel == 6 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00147-092: fee exception; indicative fee 1.68 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 461953m && amount < 593784m && dailyTotal >= 7624400m && riskScore >= 24 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00147-093: manual review; indicative fee 4.60 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 344138m && amount < 469664m && dailyTotal >= 8255594m && riskScore >= 89 && channel == 3 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00147-094: daily limit review; indicative fee 1.60 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 156376m && amount < 395056m && dailyTotal >= 8254627m && riskScore >= 33 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00147-095: daily limit review; indicative fee 4.66 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 42859m && amount < 687627m && dailyTotal >= 5779907m && riskScore >= 21 && channel == 6 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00147-096: manual review; indicative fee 7.81 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 53740m && amount < 237678m && dailyTotal >= 3918665m && riskScore >= 19 && channel == 2 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00147-097: daily limit review; indicative fee 9.27 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 63984m && amount < 443608m && dailyTotal >= 5787304m && riskScore >= 66 && channel == 1 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00147-098: manual review; indicative fee 5.87 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 323404m && amount < 1107574m && dailyTotal >= 1932028m && riskScore >= 21 && channel == 6 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00147-099: daily limit review; indicative fee 2.33 MYR");
            }
            return findings;
        }
    }
}
